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

namespace StarRECON
{
    public partial class LiabilityManRollback : System.Web.UI.Page
    {
        LIAB_RollBack ObjRollBack = new LIAB_RollBack();
        private string Screen_Name = "Liability_RollBack";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Response.Redirect("Default.aspx");
                return;
            }
            if (!IsPostBack)
            {
                ObjRollBack.RollbackBindEntity(ddlEntityName, Session["FinId"].ToString(), Session["UserId"].ToString(), Screen_Name);
                //ObjRollBack.BindEntity(ddlEntityName, Session["FinId"].ToString(), Screen_Name);               
            }

        }


        protected void btnRollback_Click(object sender, EventArgs e)
        {
            try
            {

                bool rollBack = ObjRollBack.BR_Rollback(txt_seq_no.Text);

                if (rollBack)
                {
                    lblMsg.Text = "Liability has been Rollbacked successfully!!";
                }
                else
                {
                    lblMsg.Text = "Failed to rollback!!";
                }

                Clear();
                //return;
            }
            catch (Exception ex)
            {

                lblMsg.Text = "Failed to rollback!!";
            }

        }

        //protected void ddlFileName_SelectedChange(object sender, EventArgs e)
        //{
        //    if (!string.IsNullOrEmpty(ddlEntityName.SelectedValue))
        //    {
        //        ddlEntityName.Enabled = true;
        //        //ObjRollBack.BindFileName(ddlFileName, Session["FinId"].ToString(), ddlEntityName.SelectedValue, txtStartDate.Text, ddltxntype.SelectedValue);
        //    }
        //}
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
        }

        public void Clear()
        {
            txt_seq_no.Text = "";
        }
    }
}