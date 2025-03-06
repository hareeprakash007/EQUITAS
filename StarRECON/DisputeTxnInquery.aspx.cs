using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data.OracleClient;
using Microsoft.Reporting.WebForms;
using Recon_TaskOperations;
using System.Data;
using System.Text;
using System.IO;
using Recon_Common;
using ReconDAL;
using iTextSharp;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Threading.Tasks;
using iTextSharp.text;
using StarRecon;
using System.Net;

namespace StarRECON
{
    public partial class DisputeTxnInquery : System.Web.UI.Page
    {
        BL_DisputeManageStatus DisputeManageStatus = new BL_DisputeManageStatus();
        BL_DisputeManagement objDispute = new BL_DisputeManagement();
        BL_DisputeManage DisputeManage = new BL_DisputeManage();
        ActivityLog acv = new ActivityLog();
        string EJViewerPath = HttpContext.Current.Server.MapPath(@"Files\EJViewer\");
        string PageName = "Dispute Autorized Page";
        string SeqNo = string.Empty, Pan = string.Empty, RefNum = string.Empty, TxnDate = string.Empty, TraceNo = string.Empty, TxnUnqId = string.Empty,
            AlertMsg = string.Empty;
        string amount = string.Empty;
        string TerminalID = string.Empty;
        string FileName = string.Empty;
        string NetworkName = string.Empty;
        string terminaldetails = string.Empty;
        string branchdetails = string.Empty;
        string Query;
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
                getbranchdetails();
                Page.Form.Enctype = "multipart/form-data";
                //.SetTxnViewerKeyToSession(Session["FinId"].ToString());
                HtmlGenericControl DivContent = (HtmlGenericControl)Master.FindControl("DivMasterContent");
                DivContent.Style.Add("height", "680px");
                DisputeManageStatus.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), PageName, "Dispute Registration Status");
                // BindDisputetxnAuthorizeGrid(gvTxn, Session["FinId"].ToString());
                objDispute.BindReasonCode(ddlReason, Session["FinId"].ToString(), "");
                DisputeManageStatus.BindChildBank(ddlBankType, Session["FinId"].ToString(), PageName, false);
                Bindbankname();
                DisputeManageStatus.BindReasonCode(ddlReason, Session["FinId"].ToString(), PageName);
                ddlReason.Items.RemoveAt(0);
                ddlReason.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select Remarks--", "0"));
                ddlReason.Items.Add("OTHERS");
                UserMode.Value = Session["Mode"].ToString();
                Bindbranch();


            }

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
        public void BindDisputetxnAuthorizeGrid(GridView gv, string Finid)
        {

            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                if (terminaldetails != "0")
                {
                    Query = "select DISPUTE_ID,TXN_DATE,CHN,TXN_AMOUNT,REFNUM,TRACE_NO,AUTH_CODE,TERM_ID,NETWORK_NAME,REGISTER_DATE,REGISTER_USER,CUST_NAME,CUST_MOBILENO,TXN_UNIQUE_ID,DISP_AMT,REMARKS,BANK_NAME,TERMINAL_NAME from RECON_CHARGEBACK WHERE STATUS='W'" + terminaldetails;
                }
                else
                {
                    Query = "select DISPUTE_ID,TXN_DATE,CHN,TXN_AMOUNT,REFNUM,TRACE_NO,AUTH_CODE,TERM_ID,NETWORK_NAME,REGISTER_DATE,REGISTER_USER,CUST_NAME,CUST_MOBILENO,TXN_UNIQUE_ID,DISP_AMT,REMARKS,BANK_NAME,TERMINAL_NAME from RECON_CHARGEBACK WHERE STATUS='W'";
                }
                DataTable dt = new DataTable();
                DAL.ReturnDataTable(Query, CommandType.Text, dt);

                if (dt.Rows.Count > 0)
                {
                    gv.DataSource = dt;
                    gv.DataBind();
                }
                else
                {
                    gv.DataSource = dt;
                    gv.DataBind();
                }
                dt.Clear();
            }

        }
        public void getbranchdetails()
        {
            terminaldetails = DisputeManage.terminaldetails(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString());
            terminaldetails = terminaldetails.Replace("TERMINAL_ID", "TERM_ID");
            branchdetails = DisputeManage.branchdetails(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString());
        }
        private void PopulatePager(int recordCount, int currentPage)
        {
            double dblPageCount = (double)((decimal)recordCount / decimal.Parse(ddlPageSize.SelectedValue));
            int pageCount = (int)Math.Ceiling(dblPageCount);
            pageCount = (pageCount > 15 ? 15 : pageCount);
            List<System.Web.UI.WebControls.ListItem> pages = new List<System.Web.UI.WebControls.ListItem>();
            if (pageCount > 0)
            {
                pages.Add(new System.Web.UI.WebControls.ListItem("First", "1", currentPage > 1));
                for (int i = 1; i <= pageCount; i++)
                {
                    pages.Add(new System.Web.UI.WebControls.ListItem(i.ToString(), i.ToString(), i != currentPage));
                }
                pages.Add(new System.Web.UI.WebControls.ListItem("Last", pageCount.ToString(), currentPage < pageCount));
            }
            rptPager.DataSource = pages;
            rptPager.DataBind();
        }
        protected void PageSize_Changed(object sender, EventArgs e)
        {
            Filter(1);
        }
        protected void Page_Changed(object sender, EventArgs e)
        {
            int pageIndex = 0;
            pageIndex = int.Parse((sender as LinkButton).CommandArgument);
            // gvTxn.PageIndex = int.Parse((sender as LinkButton).CommandArgument);
            Filter(pageIndex);
            //gvTxn.PageIndex = int.Parse((sender as LinkButton).CommandArgument);
            // Filter(1);

        }
        protected void gvTxn_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTxn.PageIndex = e.NewPageIndex;
            Filter(1);
        }
        protected void btnFilter_Click(object sender, EventArgs e)
        {
            if ((txtStartTxnDate.Text.ToString() != "" && txtEndTxnDate.Text.ToString() != "") || (txtStartRegisterDate.Text.ToString() != "" && txtEndRegisterDate.Text.ToString() != ""))
            {
                Filter(1);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('Kindly select Transaction OR Register Dates..!!!');", true);
            }
        }
        protected void btnAuthorize_Click(object sender, EventArgs e)
        {
            acv.AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), PageName, "Dispute Authorized Event Started");
            Manipulate("A");
            acv.AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), PageName, "Dispute Authorized Event Completed");
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {

        }
        protected void btnReject_Click(object sender, EventArgs e)
        {
            acv.AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), PageName, "Dispute De-Authorized Event Started");
            Manipulate("R");
            acv.AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), PageName, "Dispute De-Authorized Event Completed");
        }
        protected void lnkDownload_Click(object sender, EventArgs e)
        {
            LinkButton lnkbtn = sender as LinkButton;
            GridViewRow gvrow = lnkbtn.NamingContainer as GridViewRow;
            string filePath = Server.MapPath(@"Files\DisputeFile\");
            filePath = filePath + gvrow.Cells[2].Text.Replace("&nbsp;", "");
            FileName = gvrow.Cells[2].Text.Replace("&nbsp;", "");
            Response.AddHeader("Content-Disposition", "attachment;filename=\"" + FileName + "\"");
            Response.TransmitFile(filePath);
            Response.End();
        }
        protected void ddltxntype_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvChildTxn.DataSource = null;
            gvChildTxn.DataBind();
            gvTxn.DataSource = null;
            gvTxn.DataBind();
            DisputeManageStatus.BindDisputeStatus1(ddlDisputeStatus, Session["FinId"].ToString(), PageName,ddltxntype.SelectedItem.Text);
        }
        private void Filter(int PageIndex)
        {
            DisputeManageStatus.TxnFromDate = txtStartTxnDate.Text.Trim();
            DisputeManageStatus.TxnToDate = txtEndTxnDate.Text.Trim();
            DisputeManageStatus.RegisterFromDate = txtStartRegisterDate.Text.Trim();
            DisputeManageStatus.RegisterToDate = txtEndRegisterDate.Text.Trim();
            DisputeManageStatus.CHN = txtCHN.Text.Trim();
            DisputeManageStatus.AmountSource = txtAmtSrc.Text.Trim();
            DisputeManageStatus.TerminalID = txtTerminalID.Text.Trim();
            DisputeManageStatus.BranchName = ddlBranchname.SelectedItem.Text;
            DisputeManageStatus.BankName = ddlbankname.SelectedItem.Text;
            if (ddltxntype.SelectedValue == "1")
            {
                DisputeManageStatus.DisputeStatus = ddlDisputeStatus.SelectedValue;
            }
            if (ddltxntype.SelectedValue != "1" )
            {
                DisputeManageStatus.DisputeStatus = ddlDisputeStatus.SelectedItem.Text;
            }
            DisputeManageStatus.Txntype = ddltxntype.SelectedItem.Text;
            DisputeManageStatus.disputeregtype = ddldisputeregtype.SelectedValue;
            DisputeManageStatus.Branchtype = ddlbranchtype.SelectedValue;
            int RecCnt = 0;
            DisputeManageStatus.BindTxnRootGridInquery(gvTxn, HttpContext.Current.Session["FinId"].ToString(), ddlBankType.SelectedItem.Value, PageIndex, Convert.ToInt32(ddlPageSize.SelectedValue), out RecCnt, Session["Mode"].ToString(), DisputeManageStatus.DisputeStatus);
            PopulatePager(RecCnt, PageIndex);
            lblcount.Text = RecCnt.ToString();
            //gvChildTxn.DataSource = null;
            //gvChildTxn.DataBind();
            //gvTxnDisputeStatus.DataSource = null;
            //gvTxnDisputeStatus.DataBind();
            //spanTxnStatus.InnerText = string.Empty;

        }
        private DataTable exportFilter(int PageIndex)
        {
            DataTable dt = new DataTable();
            DisputeManageStatus.TxnFromDate = txtStartTxnDate.Text.Trim();
            DisputeManageStatus.TxnToDate = txtEndTxnDate.Text.Trim();
            DisputeManageStatus.RegisterFromDate = txtStartRegisterDate.Text.Trim();
            DisputeManageStatus.RegisterToDate = txtEndRegisterDate.Text.Trim();
            DisputeManageStatus.CHN = txtCHN.Text.Trim();
            DisputeManageStatus.AmountSource = txtAmtSrc.Text.Trim();
            DisputeManageStatus.TerminalID = txtTerminalID.Text.Trim();
            DisputeManageStatus.BranchName = ddlBranchname.SelectedItem.Text;
            DisputeManageStatus.BankName = ddlbankname.SelectedItem.Text;
            if (ddltxntype.SelectedValue == "1")
            {
                DisputeManageStatus.DisputeStatus = ddlDisputeStatus.SelectedValue;
            }
            if (ddltxntype.SelectedValue != "1")
            {
                DisputeManageStatus.DisputeStatus = ddlDisputeStatus.SelectedItem.Text;
            }
            DisputeManageStatus.Txntype = ddltxntype.SelectedItem.Text;
            DisputeManageStatus.disputeregtype = ddldisputeregtype.SelectedValue;
            DisputeManageStatus.Branchtype = ddlbranchtype.SelectedValue;
            int RecCnt = 0;
            dt = DisputeManageStatus.BindexportTxnRootGridInquery(gvTxn, HttpContext.Current.Session["FinId"].ToString(), ddlBankType.SelectedItem.Value, PageIndex, Convert.ToInt32(ddlPageSize.SelectedValue), out RecCnt, Session["Mode"].ToString(), DisputeManageStatus.DisputeStatus);
            PopulatePager(RecCnt, PageIndex);
            lblcount.Text = RecCnt.ToString();
            //gvChildTxn.DataSource = null;
            //gvChildTxn.DataBind();
            //gvTxnDisputeStatus.DataSource = null;
            //gvTxnDisputeStatus.DataBind();
            //spanTxnStatus.InnerText = string.Empty;
            return dt;
        }
        protected void gvTxn_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }
        protected void gvChildTxn_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //e.Row.Cells[0].Style.Add("display", "none");
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    if (e.Row.Cells[1].Text.Replace("&nbsp;", "") == Session["EJ_VIEWER_KEY"].ToString())
            //        //Session["EJFilter"] = e.Row.Cells[2].Text.Replace("&nbsp;", "") + "|" + e.Row.Cells[5].Text.Replace("&nbsp;", "") + "|" + e.Row.Cells[10].Text.Replace("&nbsp;", "") + "|" + e.Row.Cells[4].Text.Replace("&nbsp;", "");
            //        Session["EJSrc"] = e.Row.Cells[3].Text.Replace("&nbsp;", "") + "|" + e.Row.Cells[6].Text.Replace("&nbsp;", "") + "|" + e.Row.Cells[4].Text.Replace("&nbsp;", "") + "|" + e.Row.Cells[5].Text.Replace("&nbsp;", "");

            //    btnEJViewer.Visible = true;
            //    BtnEJSource.Visible = true;
            //}
        }
        protected void rbView_OnCheckChanged(object sender, EventArgs e)
        {

            foreach (GridViewRow oldrow in gvTxn.Rows)
                ((RadioButton)oldrow.FindControl("rbView")).Checked = false;
            //Set the new selected row
            RadioButton rb = (RadioButton)sender;
            GridViewRow row = (GridViewRow)rb.NamingContainer;
            ((RadioButton)row.FindControl("rbView")).Checked = true;
            GridViewRow grRow;
            for (int i = 0; i < gvTxn.Rows.Count; i++)
            {
                grRow = gvTxn.Rows[i];
                if (((RadioButton)grRow.FindControl("rbView")).Checked == true)
                {
                    amount = grRow.Cells[4].Text.Replace("&nbsp;", "");
                    Pan = grRow.Cells[3].Text.Replace("&nbsp;", "");
                    TxnDate = grRow.Cells[2].Text.Replace("&nbsp;", "");
                    RefNum = grRow.Cells[5].Text.Replace("&nbsp;", "");
                    TxnUnqId = grRow.Cells[14].Text.Replace("&nbsp;", "");
                    TerminalID = grRow.Cells[8].Text.Replace("&nbsp;", "");
                    NetworkName = grRow.Cells[9].Text.Replace("&nbsp;", "");
                    BindChildGrid(SeqNo, Pan, TxnDate, RefNum, TerminalID, NetworkName);
                    DisputeManageStatus.BindDisputeDownloadDetails(gvTxnDisputeDownload, TxnUnqId);
                    break;
                }
            }

        }
        protected void ddlBankType_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
        protected void ddlDisputeStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            Lblftrefnum.Visible = false;
            txtftrefnum.Visible = false;
            btnupdate.Visible = false;
            if (ddlDisputeStatus.SelectedValue == "A")
            {
                btnAuthorize.Visible = false;
                Lblftrefnum.Visible = false;
                txtftrefnum.Visible = false;
                btnupdate.Visible = false;
            }
            else if (ddlDisputeStatus.SelectedValue == "R")
            {
                btnReject.Visible = false;
                btnAuthorize.Visible = false;
            }
            else
            {
                btnReject.Visible = false;
                btnAuthorize.Visible = false;
                Lblftrefnum.Visible = false;
                txtftrefnum.Visible = false;
                btnupdate.Visible = false;
            }
        }
        protected void ddlReason_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlReason.SelectedItem.Text == "OTHERS")
            {
                EnterRemarks.Visible = true;
                txtRemark.Visible = true;
            }
        }
        private void BindChildGrid(string SeqNo, string Pan, string TxnDate, string Refnum, string TerminalId, string NetworkName)
        {
            try
            {

                DataSet DS = DisputeManageStatus.GetTxnChildGrid(HttpContext.Current.Session["FinId"].ToString(), ddlBankType.SelectedItem.Value, amount, Pan, TxnDate, Refnum, TerminalId, NetworkName);

                if (DS.Tables[0] == null)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('No Records Found');", true);
                    return;
                }
                gvChildTxn.DataSource = null;
                gvChildTxn.DataBind();
                gvTxnDisputeStatus.DataSource = null;
                gvTxnDisputeStatus.DataBind();

                gvChildTxn.DataSource = DS.Tables[0];
                gvChildTxn.DataBind();
                //gvTxnDisputeStatus.DataSource = DS.Tables[1];
                //gvTxnDisputeStatus.DataBind();
                //if (DS.Tables[2].Rows.Count > 0)
                //{
                //    spanTxnStatus.InnerHtml = DS.Tables[2].Rows[0]["TxnStatus"].ToString();
                //    ddlRemarks.ClearSelection();
                //    if (ddlRemarks.Items.FindByText(DS.Tables[2].Rows[0]["Remarks"].ToString()) != null)
                //        ddlRemarks.Items.FindByText(DS.Tables[2].Rows[0]["Remarks"].ToString()).Selected = true;
                //    else
                //    {
                //        ddlRemarks.Items.FindByText("OTHERS").Selected = true;
                //        txtRemarks.Text = DS.Tables[2].Rows[0]["Remarks"].ToString();
                //    }
                //}
            }
            catch (Exception ex)
            {
                DisputeManageStatus.Write("Exception in manaul Reconciliation screen" + ex.ToString());
                ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('No Records Found');", true);
            }
        }
        protected void gvTxnPresentAbsent_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow || e.Row.RowType == DataControlRowType.Header)
                e.Row.Cells[0].Style.Add("display", "none");

        }
        protected void gvResponseCode_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow || e.Row.RowType == DataControlRowType.Header)
                e.Row.Cells[0].Style.Add("display", "none");
        }
        protected void btnMatchTxn_Click(object sender, EventArgs e)
        {
            DisputeManageStatus.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), PageName, "Manual Reconciliation Button Clicked");
            Manipulate("MR");
            DisputeManageStatus.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), PageName, "Manual Reconciliation done Successfully");
        }
        private bool RootGridValidation()
        {
            if (gvTxn.Rows.Count == 0)
            {
                ShowMsg("No Records Available");
                return false;
            }
            //GridViewRow GvRow=gvTxn;
            var checkedRows = from GridViewRow msgRow in gvTxn.Rows
                              where ((CheckBox)msgRow.FindControl("chkSelect")).Checked
                              select (string)gvTxn.Rows[msgRow.RowIndex].Cells[2].Text.Replace("&nbsp;", "");
            if (checkedRows.Count() > 0)
                return true;
            else
            {
                ShowMsg("Select Transaction to process");
                return false;
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        private void Manipulate(string Type)
        {
            try
            {
                switch (Type)
                {
                    #region Complaint
                    //Accept Complaints
                    case "AC":
                        {
                            if (RootGridValidation())
                            {
                                string Msg = string.Empty;
                                foreach (GridViewRow GvRow in gvTxn.Rows)
                                {
                                    if (((CheckBox)GvRow.FindControl("chkSelect")).Checked)
                                    {
                                        SeqNo = GvRow.Cells[5].Text.Replace("&nbsp;", "");
                                        Pan = GvRow.Cells[2].Text.Replace("&nbsp;", "");
                                        TxnDate = GvRow.Cells[3].Text.Replace("&nbsp;", "");
                                        RefNum = GvRow.Cells[4].Text.Replace("&nbsp;", "");
                                        TerminalID = GvRow.Cells[14].Text.Replace("&nbsp;", "");
                                        DisputeManageStatus.ManipulateTransaction(Type, SeqNo, Pan, RefNum, TxnDate, TraceNo, TerminalID, ((ddlRemarks.SelectedItem.Text == "OTHERS") ? txtRemarks.Text.Trim() : ddlRemarks.SelectedItem.Text), out Msg);
                                        if (Msg != string.Empty)
                                            AlertMsg = AlertMsg + Msg;
                                    }
                                }
                                if (AlertMsg != "")
                                    ShowMsg(AlertMsg);
                            }
                        }
                        break;
                    case "A":
                        {
                            string Msg = string.Empty;
                            string txn_unique_id;
                            foreach (GridViewRow row in gvTxn.Rows)
                            {
                                //Find the Radio button control
                                RadioButton rb = (RadioButton)row.FindControl("rbView");
                                if (rb.Checked == true)
                                {
                                    txn_unique_id = row.Cells[14].Text;
                                    string msg = DisputeManageStatus.SendToAutorize("", "", txn_unique_id, "AUTHORIZE", "", "");
                                    ShowMsg(msg);
                                    Filter(1);
                                    gvChildTxn.DataSource = null;
                                    gvChildTxn.DataBind();
                                    return;
                                }
                                if (AlertMsg != "")
                                    ShowMsg(AlertMsg);
                            }
                        }
                        break;
                    case "R":
                        {
                            string Msg = string.Empty;
                            string msg = string.Empty;
                            string txn_unique_id;
                            foreach (GridViewRow row in gvTxn.Rows)
                            {
                                //Find the Radio button control
                                RadioButton rb = (RadioButton)row.FindControl("rbView");
                                if (rb.Checked == true)
                                {
                                    txn_unique_id = row.Cells[14].Text;
                                    if (ddlReason.SelectedItem.Text == "OTHERS")
                                    {
                                        msg = DisputeManageStatus.SendToAutorize("", "", txn_unique_id, "RETURN", txtRemark.Text.ToString(), "");
                                    }
                                    else
                                    {
                                        msg = DisputeManageStatus.SendToAutorize("", "", txn_unique_id, "RETURN", ddlReason.SelectedItem.Text.ToString(), "");
                                    }
                                    //string msg = DisputeManageStatus.SendToAutorize(txn_unique_id, "REJECT","");
                                    ShowMsg(msg);
                                    Filter(1);
                                    gvChildTxn.DataSource = null;
                                    gvChildTxn.DataBind();
                                    return;
                                }
                                if (AlertMsg != "")
                                    ShowMsg(AlertMsg);
                            }
                        }
                        break;
                    case "UP":
                        {
                            string Msg = string.Empty;
                            string msg = string.Empty;
                            string txn_unique_id;
                            foreach (GridViewRow row in gvTxn.Rows)
                            {
                                //Find the Radio button control
                                RadioButton rb = (RadioButton)row.FindControl("rbView");
                                if (rb.Checked == true)
                                {
                                    txn_unique_id = row.Cells[14].Text;
                                    msg = DisputeManageStatus.UpdateRefnum(txn_unique_id, "UPDATE", txtftrefnum.Text);

                                    //string msg = DisputeManageStatus.SendToAutorize(txn_unique_id, "REJECT","");
                                    ShowMsg(msg);
                                    return;
                                }
                                if (AlertMsg != "")
                                    ShowMsg(AlertMsg);
                            }
                        }
                        break;
                    #endregion
                }

                Filter(1);
            }
            catch (Exception Ex) { ShowMsg(Ex.Message); }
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
                ddlBranchname.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));
            }
            catch (Exception ex)
            {

            }
        }
        public DataSet Bindbranchset()
        {
            string Query = string.Empty;
            DataSet ds = new DataSet();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "Select BIC,BRANCH_NAME From RECON_CONFIG_BRANCH where DELETE_STATUS IS NULL ORDER by BRANCH_NAME  ";
                DAL.ReturnDataSet(Query, CommandType.Text, ds);

            }
            return ds;

        }
        protected void btnupdate_Click(object sender, EventArgs e)
        {
            acv.AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), PageName, "Dispute Update Event Started");
            Manipulate("UP");
            acv.AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), PageName, "Dispute Update Event Started Event Completed");
            txtftrefnum.Text = "";
        }

        protected void Btnexport_Click(object sender, EventArgs e)
        {
            char quates = '\'';
            Response.ClearContent();
            Response.Buffer = true;
            DataTable dt = new DataTable();
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "Dispute Status_" + ddlDisputeStatus.SelectedItem.Text + "_" + ddltxntype.SelectedItem.Text + ".xls" + "\""));
            Response.ContentType = "application/ms-excel";
            dt = exportFilter(1);
            string str = string.Empty;
            foreach (DataColumn dtcol in dt.Columns)
            {
                Response.Write(str + dtcol.ColumnName);
                str = "\t";
            }
            Response.Write("\n");
            foreach (DataRow dr in dt.Rows)
            {
                str = "";
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    Response.Write(str + quates.ToString().Trim() + Convert.ToString(dr[j]));
                    str = "\t";
                }
                Response.Write("\n");
            }
            Response.End();
        }
    }
}