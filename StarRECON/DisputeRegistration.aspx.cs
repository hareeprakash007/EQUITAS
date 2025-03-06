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
using StarRecon;

namespace StarRECON
{
    public partial class DisputeRegistration : System.Web.UI.Page
    {
        ActivityLog objAct = new ActivityLog();
        string FilePath = string.Empty;
        int beforepadleg, BAllength;
        string afterpadleg, BIC;
        List<string> elements = new List<string>();
        public string ScreenName = "Dispute Registration";
        private static string OutFilesPath;
        BL_DisputeManage DisputeManage = new BL_DisputeManage();
        string Msg = string.Empty;
        string ApproveRejectStatus = string.Empty;
        string terminaldetails, branchdetails;
        public void Write(string messgeText, string filePath)
        {

            using (StreamWriter w = File.AppendText(filePath))
            {
                //Log(ENCRYPT.EncryptText(messgeText), w);

                //LogEncwithDateTime(messgeText, w); // ENCRYPTING LOG MESSAGE INCLUDING WITH DATE AND TIME

                try
                {
                    w.WriteLine("{0} {1} : {2} ", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), messgeText);
                    w.Flush();
                    w.Close();
                }
                catch (Exception ex)
                {
                    ex.ToString();
                    //Write(PageName + "ChkLoginDetails Exception -->" + ex.Message, LogFilepath);

                }

            }
        }
        public void Write(string messgeText)
        {
            if (HttpContext.Current.Session["LogFileName"] != null)
                using (StreamWriter w = File.AppendText(HttpContext.Current.Session["LogFileName"].ToString().Trim()))
                {
                    w.WriteLine("{0} {1} : {2} ", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), messgeText);
                    w.Flush();
                    w.Close();
                }
            else
                HttpContext.Current.Response.Redirect("Default.aspx");
        }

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
                    getbranchdetails();
                    Write(" Branch details...");
                    Bindbranch();
                    Bindbankname();
                    btnregister.Visible = false;
                }
            }
            catch (Exception ex)
            {
                
                    Write(" Branch details..." + ex.ToString());

            }
        }

        public void getbranchdetails()
        {
            try
            {
                Write(" UserId" + HttpContext.Current.Session["UserId"].ToString());
                terminaldetails = DisputeManage.terminaldetails(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString());
                Write(" terminaldetails" + terminaldetails);
                branchdetails = DisputeManage.branchdetails(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString());
                Write(" branchdetails" + branchdetails);
                
            }
            catch (Exception ex)
            {
                Write(" Branch details..." + ex.ToString());
            }
        }

        private void GridBind()
        {

            Write(" Mastercardgridbind() in  Start...");
            DataSet ds;
            if (txtAccNo.Text.ToString() != "" && txtPan.Text.ToString() == "")
            {
                ds = DisputeManage.GridBind(HttpContext.Current.Session["FinID"].ToString(), txtAccNo.Text, txttxnDate.Text, Txtamount.Text, txtPan.Text, ddlbankname.SelectedItem.Text, ddlbankname.SelectedValue);
                Write(":-Mastercardrowcont:Query[" + ds.Tables[0].Rows.Count + "]");
                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvGeneratedResult.DataSource = ds;
                    gvGeneratedResult.DataBind();
                    btnregister.Visible = true;
                }
            }
            else if (txtPan.Text.ToString() != "" && txtAccNo.Text.ToString() == "")
            {
                ds = DisputeManage.GridBind(HttpContext.Current.Session["FinID"].ToString(), txtAccNo.Text, txttxnDate.Text, Txtamount.Text, txtPan.Text, ddlbankname.SelectedItem.Text, ddlbankname.SelectedValue);
                Write(":-Mastercardrowcont:Query[" + ds.Tables[0].Rows.Count + "]");
                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvGeneratedResult.DataSource = ds;
                    gvGeneratedResult.DataBind();
                    btnregister.Visible = true;
                }
            }
            else if (txtPan.Text.ToString() != "" && txtAccNo.Text.ToString() != "")
            {
                ds = DisputeManage.GridBind(HttpContext.Current.Session["FinID"].ToString(), txtAccNo.Text, txttxnDate.Text, Txtamount.Text, txtPan.Text, ddlbankname.SelectedItem.Text, ddlbankname.SelectedValue);
                Write(":-Mastercardrowcont:Query[" + ds.Tables[0].Rows.Count + "]");
                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvGeneratedResult.DataSource = ds;
                    gvGeneratedResult.DataBind();
                    btnregister.Visible = true;
                }
            }
          
            Write(":- Mastercardgridbind()  completed...");
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {

        }
        protected void gvGeneratedResult_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {



            }
        }
        public void btnSearch_Click(object sender, EventArgs e)
        {
            gvGeneratedResult.Visible = true;

            GridBind();
        }
        public void clear()
        {
            ddlBranchname.ClearSelection();
            txttxnDate.Text = string.Empty;
            txtcustname.Text = string.Empty;
            txtmobile.Text = string.Empty;
            txtAccNo.Text = string.Empty;
            txtPan.Text = string.Empty;
            Txtamount.Text = string.Empty;
            gvGeneratedResult.Visible = false;
            btnregister.Visible = false;
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        protected void gvGeneratedResult_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
        protected void gvGeneratedResult_RowCommand(object sender, GridViewCommandEventArgs e)
        {
        }
        public void btnregister_Click(object sender, EventArgs e)
        {
            objAct.AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), ScreenName, "Dispute Registration Event Started");
            string txn_unique_id, branchname, custname, custmoble, DispensedAmount, terminalname, bankname,entity,bankcode;
            foreach (GridViewRow row in gvGeneratedResult.Rows)
            {
                //Find the Radio button control
                RadioButton rb = (RadioButton)row.FindControl("rbselecttxn");
                if (rb.Checked == true)
                {
                    txn_unique_id = row.Cells[11].Text;
                    terminalname = row.Cells[12].Text;
                    entity = row.Cells[14].Text;
                    bankname = ddlbankname.SelectedItem.Text;
                    branchname = ddlBranchname.SelectedItem.Text;
                    bankcode = ddlbankname.SelectedValue;
                    custname = txtcustname.Text;
                    custmoble = txtmobile.Text;
                    DispensedAmount = txtDispensedAmt.Text;
                    string msg = DisputeManage.ManipulateDisputeregister(txn_unique_id, branchname, custname, custmoble, "", DispensedAmount = txtDispensedAmt.Text, terminalname, bankname, entity);
                    ShowMsg(msg);
                    clear();
                    return;
                }
            }
            objAct.AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), ScreenName, "Dispute Registration Event Completed");
        }

        public void Bindbranch()
        {
            try
            {
                ddlBranchname.Items.Clear();
                string Qry = string.Empty;
                DataSet ds = Bindbranchset();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddlBranchname.DataSource = ds.Tables[0];
                    ddlBranchname.DataTextField = "BRANCH_NAME";
                    ddlBranchname.DataValueField = "BIC";
                    ddlBranchname.DataBind();
                }
                //ddlBranchname.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));
            }
            catch (Exception ex)
            {
                Write(":."  + ex.ToString());
            }
        }

        public DataSet Bindbranchset()
        {
            string Query = string.Empty;
            DataSet ds = new DataSet();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                try
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Write("branchdetails:." + branchdetails);
                    if (branchdetails != "0")
                    {
                        Query = "Select BIC,BRANCH_NAME From RECON_CONFIG_BRANCH where DELETE_STATUS IS NULL  " + branchdetails;
                        Write("Query:." + Query);
                    }
                    else
                    {
                        Query = "Select BIC,BRANCH_NAME From RECON_CONFIG_BRANCH where DELETE_STATUS IS NULL ORDER BY  BRANCH_NAME ";
                    }
                    DAL.ReturnDataSet(Query, CommandType.Text, ds);
                }
                catch (Exception ex)
                {
                    Write(":." + ex.ToString());
                }

            }
            return ds;

        }


        public void Bindbankname()
        {
            try
            {
                ddlbankname.Items.Clear();
                string Qry = string.Empty;
                DataSet ds = Bindbanknameset();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddlbankname.DataSource = ds.Tables[0];
                    ddlbankname.DataTextField = "BANK_NAME";
                    ddlbankname.DataValueField = "BANK_CODE";
                    ddlbankname.DataBind();
                }
                ddlbankname.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));
            }
            catch (Exception ex)
            {

            }
        }
        public DataSet Bindbanknameset()
        {
            string Query = string.Empty;
            DataSet ds = new DataSet();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "select BANK_CODE,BANK_NAME from RECON_CONFIG_BANKNAME where STATUS='A'  ORDER by BANK_NAME ";
                DAL.ReturnDataSet(Query, CommandType.Text, ds);

            }
            return ds;
        }
    }
}