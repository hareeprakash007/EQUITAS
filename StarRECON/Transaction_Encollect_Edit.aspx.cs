using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Drawing;
using Recon_TaskOperations;

namespace StarRECON
{
    public partial class Transaction_Encollect_Edit : System.Web.UI.Page
    {
        private string ScreenName = "Transaction Encollect Edit Page";
        BL_Txn_Encollect_Edit objTxnEncollectEdit = new BL_Txn_Encollect_Edit();
        string Msg = string.Empty;
        public string textBox1_ClientID = "";
        public string textBox2_ClientID = "";

        public string pageMode = "search";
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
                    ddlEntity.Items.Add(new ListItem("Encollect", "ENCOLECT"));                 
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objTxnEncollectEdit.Write("FinDetailConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnFilter_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = objTxnEncollectEdit.BindGridForTXN_NO(GridTxnSplit, Session["FinId"].ToString(), txtUnique_Id.Text, ddlEntity.SelectedItem.Value,txtPaySlipNo.Text);
            clearAll();
            dt.Clear();
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearAll();          
            Response.Redirect("Recon.aspx", false);
        }
        private void clearAll()
        {
            txtUnique_Id.Text = "";
            txtPaySlipNo.Text = "";

        }
        protected void GridTxnSplit_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridTxnSplit.EditIndex = e.NewEditIndex;
            string txnId = GridTxnSplit.DataKeys[e.NewEditIndex].Value.ToString();
            //string  payslip = GridTxnSplit.Rows[e.NewEditIndex].Cells[6].Text;
            objTxnEncollectEdit.BindGridForTXN_NO(GridTxnSplit, Session["FinId"].ToString(), txnId, ddlEntity.SelectedItem.Value, txtPaySlipNo.Text);
        }
        protected void GridTxnSplit_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            string txnId = GridTxnSplit.DataKeys[e.RowIndex].Value.ToString();
           // string payslip = GridTxnSplit.Rows[e.RowIndex].Cells[6].Text;
            
            GridViewRow row = (GridViewRow)GridTxnSplit.Rows[e.RowIndex];
            //TextBox payslip = (TextBox)row.Cells[6].Controls[0];
            GridTxnSplit.EditIndex = -1;
            objTxnEncollectEdit.BindGridForTXN_NO(GridTxnSplit, Session["FinId"].ToString(), txnId, ddlEntity.SelectedItem.Value, txtPaySlipNo.Text);
        }       
      
        protected void GridTxnSplit_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {

            string txnId = GridTxnSplit.DataKeys[e.RowIndex].Value.ToString();
          
            GridViewRow row = (GridViewRow)GridTxnSplit.Rows[e.RowIndex];
            Label lblID = (Label)row.FindControl("lblID");
            TextBox AC_NUM = (TextBox)row.Cells[3].Controls[0];
            TextBox textTerminal = (TextBox)row.Cells[4].Controls[0];
            TextBox textProductType = (TextBox)row.Cells[5].Controls[0];
            TextBox PaySlipNo = (TextBox)row.Cells[6].Controls[0];
            GridTxnSplit.EditIndex = -1;
            bool output = objTxnEncollectEdit.SplitUpdateTransaction(Session["FinId"].ToString(), txnId, textTerminal.Text, textProductType.Text, AC_NUM.Text, PaySlipNo.Text);
     if (output == false) {
         string Message = "ACCOUNT NUMBER NOT MATCHED IN BKSTMT";
         ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Message + "');", true);
     }
     objTxnEncollectEdit.BindGridForTXN_NO(GridTxnSplit, Session["FinId"].ToString(), txnId, ddlEntity.SelectedItem.Value, txtPaySlipNo.Text);
        }



    }
}