using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_TaskOperations;
using Recon_Configuration;

namespace StarRECON
{
    public partial class Encollect_Movement : System.Web.UI.Page
    {
        private string ScreenName = " Encollect Movement Page";
        string TxnType = string.Empty;
        BL_Encollect_Move objEncollectMove = new BL_Encollect_Move();
        BL_Config_Entity obj = new BL_Config_Entity();
        //string Msg = string.Empty;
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

                objEncollectMove.BindAccono(ddlAcno);
                objEncollectMove.BindTxnUniqueId(ddlTxnUniqueId);
                ddlAcno.SelectedValue = "0";
                ddlTxnUniqueId.SelectedValue = "0";
                LockField();
            }

        }
        protected void ddlEntity_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlAcno.Enabled = true;
            ddlTxnUniqueId.Enabled = true;
            ddlEntityMovetype.Enabled = true;
        }
        protected void ddlAcno_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            ddlTxnUniqueId.Enabled = false;
           
        }
        protected void ddlTxnUniqueId_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlAcno.Enabled = false;
           
            
        }
        
        void LockField()
        {
            ddlAcno.Enabled = false;
            ddlTxnUniqueId.Enabled = false;
            ddlEntityMovetype.Enabled = false;
        }
        void ClearFields()
       {
           ddlEntity.SelectedIndex = 0;
           ddlAcno.SelectedIndex = 0;
           ddlTxnUniqueId.SelectedIndex = 0;
           ddlEntityMovetype.SelectedIndex = 0;

       }
        protected void btnMove_Click(object sender, EventArgs e)
        {
            string msg= string.Empty;
            string selectedDrop = string.Empty;
            try
            {
                if (ddlAcno.SelectedValue != "0" && ddlAcno.SelectedValue !="")
                {
                    selectedDrop = "1";
                }
                else if (ddlTxnUniqueId.SelectedValue != "0" && ddlTxnUniqueId.SelectedValue != "")
                {
                    selectedDrop = "2";
                }
                msg = objEncollectMove.MoveEntity(Session["FinID"].ToString(), ddlEntity.SelectedValue, ddlAcno.SelectedValue, ddlTxnUniqueId.SelectedValue,selectedDrop,ddlEntityMovetype.SelectedValue);
                 if (msg != "There is no data in encollect exception")
                 {
                     lblMsg.Visible = true;
                     lblMsg.Text = "Respective date files has been Rollbacked Successfully!!";
                     ClearFields();
                 }
                 else
                 {
                     lblMsg.Visible = true;
                     lblMsg.Text = "Respective date files not been moved please check!!";
                     ClearFields();
                 }
                    return;
                
                
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objEncollectMove.Write("Rollback:- Exception--> " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "')", true);
                }
            }

        }
        protected void btnCancelInt_Click(object sender, EventArgs e)
        {
            Response.Redirect("Recon.aspx", false);
        }
    }
}