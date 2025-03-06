using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_TaskOperations;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;

namespace StarRECON
{
    public partial class RollbackEntity : System.Web.UI.Page
    {
        BL_Task_RollBack ObjRollBack = new BL_Task_RollBack();
        //RollbackEntity ObjRollBackEntity = new RollbackEntity();
        private string Screen_Name = "RollBackEntity";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Response.Redirect("Default.aspx");
                return;
            }
            if (!IsPostBack)
            {
                ObjRollBack.RollbackBindEntity(ddlEntityName, Session["FinId"].ToString(), Screen_Name);
            }
            ObjRollBack.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Roolback", "Rollback Screen");
        }




        protected void btnRollback_Click(object sender, EventArgs e)
        {
            try
            {

                string Msg = string.Empty;
                DataTable dt = ObjRollBack.CheckFileEntry(ddlEntityName.SelectedValue, txtStartDate.Text, Session["FinId"].ToString());
                if (dt.Rows.Count > 0)
                {
                    lblMsg.Text = "Respective date files are Processing";
                    Clear();
                    return;

                }
                else
                {
                    string Date_current_time = DateTime.Now.ToString("yyyy-MM-dd h:mm:ss tt");
                    Msg = ObjRollBack.RollbackEntity(ddlEntityName.SelectedValue, txtStartDate.Text, Session["FinId"].ToString());
                    ObjRollBack.Write("Rollback:- Return Value--> " + Msg);
                    lblMsg.Text = "Respective date files has been Rollbacked Successfully!!";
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


        public void Clear()
        {
            txtStartDate.Text = "";
            ddlEntityName.SelectedIndex = 0;
           
        }


    }
}