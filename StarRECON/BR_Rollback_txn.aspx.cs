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
    public partial class BR_Rollback_txn : System.Web.UI.Page
    {
        BL_Task_BR_RollBack ObjRollBack = new BL_Task_BR_RollBack();
        private string Screen_Name = "BR_RollBack";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Response.Redirect("Default.aspx");
                return;
            }
            if (!IsPostBack)
            {

            }

        }


        protected void btnRollback_Click(object sender, EventArgs e)
        {
            try
            {

                bool rollBack = ObjRollBack.BR_Rollback(txt_seq_no.Text);

                if (rollBack)
                {
                    lblMsg.Text = "BR Rollback has been processed successfully!!";
                }
                else
                {
                    lblMsg.Text = "Failed to rollbacked!!";
                }

                Clear();
                //return;
            }
            catch (Exception ex)
            {

                lblMsg.Text = "Failed to rollbacked!!";
            }

        }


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