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
    public partial class BR_Rollback_File : System.Web.UI.Page
    {
        BL_Task_RollBack ObjRollBack = new BL_Task_RollBack();
        private string Screen_Name = "RollBack";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Response.Redirect("Default.aspx");
                return;
            }
            if (!IsPostBack)
            {
                ObjRollBack.BindEntity(ddlEntityName, Session["FinId"].ToString(), Screen_Name);               
            }
            ObjRollBack.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Roolback", "Rollback Screen");
        }
        protected void txtStartDate_TextChanged(object sender, EventArgs e)
        {
            //ddlEntityName.Enabled = true;
            //ObjRollBack.BindFileName(ddlFileName, Session["FinId"].ToString(), ddlEntityName.SelectedValue, txtStartDate.Text,ddltxntype.SelectedValue);
        }
        protected void ddlFileName_SelectedChange(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ddlEntityName.SelectedValue) && !string.IsNullOrEmpty(txtStartDate.Text))
            {
                ddlEntityName.Enabled = true;
                //ObjRollBack.BindFileNameForBR(ddlFileName, Session["FinId"].ToString(), ddlEntityName.SelectedValue, txtStartDate.Text, ddltxntype.SelectedValue);
            }
        }
        protected void ddltxntype_SelectedChange(object sender, EventArgs e)
        {
            ddlEntityName.Enabled = true;
            ObjRollBack.BindFileNameForBR(ddlFileName, Session["FinId"].ToString(), ddlEntityName.SelectedValue, txtStartDate.Text, ddltxntype.SelectedValue);
        }
        //protected void btnRollback_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        string Msg = string.Empty;
        //        if (rblExtractUpload.SelectedValue == "E")
        //        {
        //            Msg = ObjRollBack.Rollback(Session["FinID"].ToString(), Session["FinID"].ToString(), ddlEntityName.SelectedValue, txtStartDate.Text, rblExtractUpload.SelectedValue, ddlFileName.SelectedValue);

        //        }
        //        else if (rblExtractUpload.SelectedValue == "U")
        //        {
        //            Msg = ObjRollBack.Rollback(Session["FinID"].ToString(), Session["FinID"].ToString(), ddlEntityName.SelectedValue, txtStartDate.Text, rblExtractUpload.SelectedValue, ddlFileName.SelectedValue);
        //        }

        //        else if (rblExtractUpload.SelectedValue == "B")
        //        {
        //            Msg = ObjRollBack.Rollback(Session["FinID"].ToString(), Session["FinID"].ToString(), ddlEntityName.SelectedValue, txtStartDate.Text, rblExtractUpload.SelectedValue, ddlFileName.SelectedValue);
        //        }

        //        lblMsg.Text = "Respective date files has been Rollbacked Successfully!!";
        //        Clear();
        //        return;

        //    }
        //    catch (Exception ex)
        //    {
        //        if (!ex.Message.Contains("Thread was being aborted"))
        //        {
        //            ObjRollBack.Write("Rollback:- Exception--> " + ex.Message, Session["LogFileName"].ToString());
        //            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "')", true);
        //        }
        //    }

        //}
        protected void btnRollback_Click(object sender, EventArgs e)
        {
            try
            {
                string Message = ObjRollBack.Validation(rblExtractUpload.SelectedValue, Session["FinId"].ToString(), ddlFileName.SelectedValue, ddlEntityName.SelectedValue, txtStartDate.Text.ToUpper());
                if (string.IsNullOrEmpty(Message))
                {
                    string Msg = string.Empty;
                    if (ddltxntype.SelectedValue == "1")
                    {
                        Msg = ObjRollBack.Rollback(Session["FinID"].ToString(), Session["FinID"].ToString(), ddlEntityName.SelectedValue, txtStartDate.Text, rblExtractUpload.SelectedValue, ddlFileName.SelectedValue, ddltxntype.SelectedValue);
                    }
                    else if (ddltxntype.SelectedValue == "2")
                    {
                        Msg = ObjRollBack.RollbackNOSTRO(Session["FinID"].ToString(), Session["FinID"].ToString(), ddlEntityName.SelectedValue, txtStartDate.Text, rblExtractUpload.SelectedValue, ddlFileName.SelectedValue, ddltxntype.SelectedValue);
                    }
                    lblMsg.Text = "Respective date files has been Rollbacked Successfully!!";
                    Clear();
                    return;
                }
                else
                {
                    lblMsg.Text = Message;
                    
                    Clear();
                    return;
                }

            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjRollBack.Write("Rollback:- Exception--> " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "')", true);
                }
            }

        }

 
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
        }
        protected void BtnUserlock_Click(object sender, EventArgs e)
        {
            ObjRollBack.Userlock();
            lblMsg.Text = "User Unlocked Successfully!!";
        }
        public void Clear()
        {
            txtStartDate.Text = "";
            ddlEntityName.SelectedIndex = 0;
            rblExtractUpload.SelectedIndex = 0;
            ddlFileName.SelectedIndex = 0;
            ddltxntype.SelectedIndex = 0;
        }

        protected void BtnUnupload_Click(object sender, EventArgs e)
        {
            try
            {
                string Msg = string.Empty;
                Msg = ObjRollBack.Rollbackunupload(Session["FinID"].ToString(), Session["FinID"].ToString(), ddlEntityName.SelectedValue, txtStartDate.Text, rblExtractUpload.SelectedValue, ddlFileName.SelectedValue, "");
                lblMsg.Text = Msg;
                lblMsg.Text = "Respective date files has been Rollbacked Successfully!!";
                Clear();
                return;
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjRollBack.Write("Rollback:- Exception--> " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "')", true);
                }
            }
        }

        protected void ddlProcessType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProcessType.SelectedItem.Value == "1")
            {
                btnRollback.Visible = true;
                BtnUnupload.Visible = false;
            }
            else if (ddlProcessType.SelectedItem.Value == "2")
            {
                BtnUnupload.Visible = true;
                btnRollback.Visible = false;
            }
            else
            {
                BtnUnupload.Visible = false;
                btnRollback.Visible = false;
            }

        }
      
    }
}