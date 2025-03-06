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
using System.Configuration;
using System.Xml;
using Recon_Configuration;

namespace StarRECON
{
    public partial class DisputeRegistrationStatus : System.Web.UI.Page
    {

        Config_Networksettlentry settleentry = new Config_Networksettlentry();
        BL_DisputeManageStatus DisputeManageStatus = new BL_DisputeManageStatus();
        BL_DisputeManagement objDispute = new BL_DisputeManagement();
        BL_DisputeManage DisputeManage = new BL_DisputeManage();
        ActivityLog acv = new ActivityLog();
        string EJViewerPath = HttpContext.Current.Server.MapPath(@"Files\EJViewer\");
        string PageName = "Dispute Registration Status";
        string SeqNo = string.Empty, Pan = string.Empty, RefNum = string.Empty, TxnDate = string.Empty, TraceNo = string.Empty, TxnUnqId = string.Empty,
            AlertMsg = string.Empty, DisputeID = string.Empty;
        string amount = string.Empty;
        string TerminalID = string.Empty;
        string FilePath = string.Empty;
        string NetworkName = string.Empty;
        string terminaldetails = string.Empty;
        string branchdetails = string.Empty;
        string aaaa, bbbb;
        string debitacc, creditacc, txnamt;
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
                //==========================Fileupload1====================================
                if (Session["FileUpload1"] == null && fileUpload1.HasFile)
                {
                    Session["FileUpload1"] = fileUpload1;
                }
                else if (Session["FileUpload1"] != null && (!fileUpload1.HasFile))
                {
                    fileUpload1 = (FileUpload)Session["FileUpload1"];
                }
                else if (fileUpload1.HasFile)
                {
                    Session["FileUpload1"] = fileUpload1;
                }
                //=================================Fileupload2======================
                if (Session["FileUpload2"] == null && fileUpload2.HasFile)
                {
                    Session["FileUpload2"] = fileUpload2;
                }
                else if (Session["FileUpload2"] != null && (!fileUpload2.HasFile))
                {
                    fileUpload2 = (FileUpload)Session["FileUpload2"];
                }
                else if (fileUpload2.HasFile)
                {
                    Session["FileUpload2"] = fileUpload2;
                }
                //======================================================
                Page.Form.Enctype = "multipart/form-data";
                //.SetTxnViewerKeyToSession(Session["FinId"].ToString());
                HtmlGenericControl DivContent = (HtmlGenericControl)Master.FindControl("DivMasterContent");
                DivContent.Style.Add("height", "680px");
                getbranchdetails();                
                DisputeManageStatus.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), PageName, "Dispute Registration Status");
                //DisputeManageStatus.BindDisputetxnGrid(gvTxn, Session["FinId"].ToString(), terminaldetails);
                objDispute.BindReasonCode(ddlReason, Session["FinId"].ToString(), "");
                DisputeManageStatus.BindChildBank(ddlBankType, Session["FinId"].ToString(), PageName, false);
              
                DisputeManageStatus.BindReasonCode(ddlReason, Session["FinId"].ToString(), PageName);
                ddlReason.Items.RemoveAt(0);
                ddlReason.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select Reason--", "0"));
                ddlReason.Items.Add("OTHERS");
                UserMode.Value = Session["Mode"].ToString();
                Bindbranch();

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
        protected void btnSendToAutorize_Click(object sender, EventArgs e)
        {
            //FilePath = Server.MapPath(@"Files\DisputeFile\");

            //string filename = fileUpload1.FileName.ToString();
            //fileUpload1.SaveAs(Server.MapPath(FilePath + filename));
            acv.AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), PageName, "Dispute Authorized Event Started");
            Manipulate("SA");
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

        //protected void btnUpload_Click(object sender, EventArgs e)
        //{



        //    //con.Open();
        //    //SqlCommand cmd = new SqlCommand("insert into FilesTable(FileName,FilePath) values(@Name,@Path)", con);
        //    //cmd.Parameters.AddWithValue("@Name", filename);
        //    //cmd.Parameters.AddWithValue("@Path", "Files/" + filename);
        //    //cmd.ExecuteNonQuery();
        //    //con.Close();
        //    //BindGridviewData();
        //}

        //private void SendToAutorize(int PageIndex)
        //{
        //    DisputeManageStatus.TxnFromDate = txtStartTxnDate.Text.Trim();
        //    DisputeManageStatus.TxnToDate = txtEndTxnDate.Text.Trim();
        //    DisputeManageStatus.RegisterFromDate = txtStartRegisterDate.Text.Trim();
        //    DisputeManageStatus.RegisterToDate = txtEndRegisterDate.Text.Trim();
        //    DisputeManageStatus.CHN = txtCHN.Text.Trim();
        //    DisputeManageStatus.BranchName = ddlBranchname.SelectedItem.Text;
        //    int RecCnt = 0;
        //    DisputeManageStatus.BindTxnRootGrid(gvTxn, HttpContext.Current.Session["FinId"].ToString(), ddlBankType.SelectedItem.Value, PageIndex, Convert.ToInt32(ddlPageSize.SelectedValue), out RecCnt, Session["Mode"].ToString());
        //    PopulatePager(RecCnt, PageIndex);
        //    lblcount.Text = RecCnt.ToString();
        //}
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
            int RecCnt = 0;
            DisputeManageStatus.BindTxnRootGrid(gvTxn, HttpContext.Current.Session["FinId"].ToString(), ddlBankType.SelectedItem.Value, PageIndex, Convert.ToInt32(ddlPageSize.SelectedValue), out RecCnt, Session["Mode"].ToString(), DisputeManageStatus.DisputeStatus);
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
            int RecCnt = 0;
            dt=DisputeManageStatus.BindexportTxnRootGrid(gvTxn, HttpContext.Current.Session["FinId"].ToString(), ddlBankType.SelectedItem.Value, PageIndex, Convert.ToInt32(ddlPageSize.SelectedValue), out RecCnt, Session["Mode"].ToString(), DisputeManageStatus.DisputeStatus);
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
                    amount = grRow.Cells[5].Text.Replace("&nbsp;", "");
                    Pan = grRow.Cells[4].Text.Replace("&nbsp;", "");
                    TxnDate = grRow.Cells[3].Text.Replace("&nbsp;", "");
                    RefNum = grRow.Cells[6].Text.Replace("&nbsp;", "");
                    TerminalID = grRow.Cells[9].Text.Replace("&nbsp;", "");
                    NetworkName = grRow.Cells[10].Text.Replace("&nbsp;", "");
                    BindChildGrid(SeqNo, Pan, TxnDate, RefNum, TerminalID, NetworkName);
                    break;
                }
            }

        }
        protected void ddlBankType_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        protected void ddltxntype_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvChildTxn.DataSource = null;
            gvChildTxn.DataBind();
            gvTxn.DataSource = null;
            gvTxn.DataBind();
            DisputeManageStatus.BindDisputeStatus1(ddlDisputeStatus, Session["FinId"].ToString(), PageName,ddltxntype.SelectedItem.Text);
            if (ddltxntype.SelectedValue == "3")//R.OFFUS
            {
                txtdisputeid.Visible = true;
                Lbldisputeid.Visible = true;
                btnupdate.Visible = true;
                btnSendtoAutorize.Visible = false;
                fileUpload1.Visible = false;
                fileUpload2.Visible = false;
                BtnOnusgenxml.Visible = false;
                txtRemark.Visible = false;
                Label4.Visible = false;
                txtoffusstatus.Visible = false;
                btnoffusstatus.Visible = false;
                BtnROnusgenxml.Visible = true;
            }
            else if (ddltxntype.SelectedValue == "1")//ONUS
            {
                txtdisputeid.Visible = false;
                Lbldisputeid.Visible = false;
                btnupdate.Visible = false;
                btnSendtoAutorize.Visible = true;
                fileUpload1.Visible = true;
                fileUpload2.Visible = true;
                BtnOnusgenxml.Visible = true;
                txtRemark.Visible = true;
                Label4.Visible = false;
                txtoffusstatus.Visible = false;
                btnoffusstatus.Visible = false;
                BtnROnusgenxml.Visible = false;
            }
            else if (ddltxntype.SelectedValue == "2")//OFFUS
            {
                txtdisputeid.Visible = false;
                Lbldisputeid.Visible = false;
                btnupdate.Visible = false;
                btnSendtoAutorize.Visible = false;
                fileUpload1.Visible = false;
                fileUpload2.Visible = false;
                BtnOnusgenxml.Visible = false;
                txtRemark.Visible = false;
                Label4.Visible = true;
                txtoffusstatus.Visible = true;
                btnoffusstatus.Visible = true;
                BtnROnusgenxml.Visible = false;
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

        protected void ddlDisputeStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlstatus.Visible = false;
            Label3.Visible = false;
            BtnStatus.Visible = false;
            if (ddlDisputeStatus.SelectedValue == "W")
                btnSendtoAutorize.Visible = false;
            else if (ddlDisputeStatus.SelectedValue == "R")
            {
                btnReject.Visible = false;
                btnSendtoAutorize.Visible = false;
            }
            else
            {
                btnReject.Visible = true;
                btnSendtoAutorize.Visible = true;
            }

            if (ddltxntype.SelectedItem.Text == "R.ONUS" && ddlDisputeStatus.SelectedItem.Text == "Settled")
            {
                ddlstatus.Visible = true;
                Label3.Visible = true;
                BtnStatus.Visible = true;
            }
        }

        private void BindChildGrid(string SeqNo, string Pan, string TxnDate, string Refnum, string TerminalId, string NetworkName)
        {
            try
            {

                DataSet DS = DisputeManageStatus.GetTxnChildGrid(HttpContext.Current.Session["FinId"].ToString(), ddlBankType.SelectedItem.Value, amount, Pan, TxnDate, Refnum, TerminalID, NetworkName);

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
        protected void Browsed_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtCHN.Text = fileUpload1.FileName.ToString();
            txtCHN.Text = fileUpload2.FileName.ToString();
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
                                        SeqNo = GvRow.Cells[6].Text.Replace("&nbsp;", "");
                                        Pan = GvRow.Cells[3].Text.Replace("&nbsp;", "");
                                        TxnDate = GvRow.Cells[4].Text.Replace("&nbsp;", "");
                                        RefNum = GvRow.Cells[5].Text.Replace("&nbsp;", "");
                                        TerminalID = GvRow.Cells[15].Text.Replace("&nbsp;", "");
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
                    case "SA":
                        {
                            string Msg = string.Empty;
                            string txn_unique_id;
                            foreach (GridViewRow row in gvTxn.Rows)
                            {
                                //Find the Radio button control
                                RadioButton rb = (RadioButton)row.FindControl("rbView");
                                if (rb.Checked == true)
                                {
                                    DisputeID = row.Cells[2].Text;
                                    txn_unique_id = row.Cells[15].Text;
                                    FilePath = Server.MapPath(@"Files\DisputeFile\");
                                    string filename = Path.GetFileName(fileUpload1.PostedFile.FileName);
                                    string filename2 = Path.GetFileName(fileUpload2.PostedFile.FileName);
                                    fileUpload1.SaveAs(FilePath + DisputeID + "_" + filename);
                                    fileUpload2.SaveAs(FilePath + DisputeID + "_" + filename2);
                                    //DisputeManageStatus.ManipulateTransactionFile(filename, FilePath);
                                    if (!DisputeManageStatus.checkFileNameExists(DisputeID + "_" + filename, txn_unique_id))
                                    {
                                        string msg = DisputeManageStatus.SendToAutorize(DisputeID + "_" + filename, FilePath, txn_unique_id, "UPDATE", txtRemark.Text.ToString(), DisputeID + "_" + filename2);
                                    ShowMsg(msg);
                                    Filter(1);
                                    gvChildTxn.DataSource = null;
                                    gvChildTxn.DataBind();
                                    }
                                    else
                                    {
                                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('The File already Uploaded for this dispute...');", true);
                                    }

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
                                    DisputeID = row.Cells[2].Text;
                                    txn_unique_id = row.Cells[15].Text;
                                    FilePath = Server.MapPath(@"Files\DisputeFile\");
                                    string filename = Path.GetFileName(fileUpload1.PostedFile.FileName);
                                    string filename2 = Path.GetFileName(fileUpload2.PostedFile.FileName);
                                    fileUpload1.SaveAs(FilePath + DisputeID + "_" + filename);
                                    fileUpload2.SaveAs(FilePath + DisputeID + "_" + filename2);
                                    if (ddlReason.SelectedItem.Text == "OTHERS")
                                    {
                                        msg = DisputeManageStatus.SendToAutorize(DisputeID + "_" + filename, FilePath, txn_unique_id, "REJECT", txtRemark.Text.ToString(), DisputeID + "_" + filename2);
                                       // msg = DisputeManageStatus.SendToAutorize("", "", txn_unique_id, "REJECT", txtRemark.Text.ToString(), "");
                                    }
                                    else
                                    {
                                        msg = DisputeManageStatus.SendToAutorize(DisputeID + "_" + filename, FilePath, txn_unique_id, "REJECT", txtRemark.Text.ToString(), DisputeID + "_" + filename2);
                                      //  msg = DisputeManageStatus.SendToAutorize("", "", txn_unique_id, "REJECT", ddlReason.SelectedItem.Text.ToString(), "");
                                    }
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
                                    txn_unique_id = row.Cells[15].Text;
                                    msg = DisputeManageStatus.Updatedisputeid(txn_unique_id, "UPDATE", txtdisputeid.Text);

                                    //string msg = DisputeManageStatus.SendToAutorize(txn_unique_id, "REJECT","");
                                    ShowMsg(msg);
                                    return;
                                }
                                if (AlertMsg != "")
                                    ShowMsg(AlertMsg);
                            }
                        }
                        break;
                    case "UPSTATUS":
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
                                    txn_unique_id = row.Cells[15].Text;
                                    //msg = DisputeManageStatus.Updatedisputeid(txn_unique_id, "UPSTATUS", ddlstatus.SelectedItem.Text);
                                    msg = DisputeManageStatus.SendToAutorize("", "", txn_unique_id, "UPSTATUS", ddlstatus.SelectedItem.Text, "");
                                    //string msg = DisputeManageStatus.SendToAutorize(txn_unique_id, "REJECT","");
                                    ShowMsg(msg);
                                    return;
                                }
                                if (AlertMsg != "")
                                    ShowMsg(AlertMsg);
                            }
                        }
                        break;
                       case "UPOFFUS":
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
                                    txn_unique_id = row.Cells[15].Text;
                                    //msg = DisputeManageStatus.Updatedisputeid(txn_unique_id, "UPSTATUS", ddlstatus.SelectedItem.Text);
                                    msg = DisputeManageStatus.SendToAutorize("", "", txn_unique_id, "UPOFFUS", txtoffusstatus.Text, "");
                                    //string msg = DisputeManageStatus.SendToAutorize(txn_unique_id, "REJECT","");
                                    ShowMsg(msg);
                                    return;
                                }
                                if (AlertMsg != "")
                                    ShowMsg(AlertMsg);
                            }
                        }
                        break;
                       case "UPFTREFNUM":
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
                                    txn_unique_id = row.Cells[15].Text;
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
            txtdisputeid.Text = "";
        }

        protected void BtnStatus_Click(object sender, EventArgs e)
        {
            acv.AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), PageName, "Dispute Update Event Started");
            Manipulate("UPSTATUS");
            acv.AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), PageName, "Dispute Update Event Started Event Completed");
            txtdisputeid.Text = "";
        }

        protected void btnoffusstatus_Click(object sender, EventArgs e)
        {
            acv.AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), PageName, "Dispute Update Event Started");
            Manipulate("UPOFFUS");
            acv.AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), PageName, "Dispute Update Event Started Event Completed");
            txtdisputeid.Text = "";
        }

        protected void BtnROnusgenxml_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            foreach (GridViewRow GvRow in gvTxn.Rows)
            {
                if (((CheckBox)GvRow.FindControl("chkSelect")).Checked)
                {
                    TxnUnqId = GvRow.Cells[15].Text.Replace("&nbsp;", "");
                    DisputeID = GvRow.Cells[2].Text.Replace("&nbsp;", "");
                }
                else
                {
                    DisputeID = "";
                    TxnUnqId = "";
                }
                if (DisputeID != "" && TxnUnqId != "")
                {
                    aaaa = aaaa + DisputeID + ",";
                    bbbb = bbbb + TxnUnqId + ",";
                }

            }
            string ccc = aaaa.Substring(0, aaaa.Length - 1);
            string ddd = bbbb.Substring(0, bbbb.Length - 1);
            ccc = ccc.Replace(",", "','");
            ddd = ddd.Replace(",", "','");
            dt = settleentry.Gridpostingdisputeposting(ddd, ccc);
            if (dt.Rows.Count == 0)
            {
                if (ddlAdjtype.SelectedValue == "1")
                {
                    SingleCreditXMLSettleEntry(ddd, ccc);
                }
                else if (ddlAdjtype.SelectedValue == "2")
                {
                    BulkCreditXML(ddd, ccc);
                }
                else
                {
                    ShowMsg("Please select Adjustment Type");
                }
            }
            else
            {
                ShowMsg("Already transcation Posted");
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
        private void SingleCreditXMLSettleEntry(string TxnUnqId, string DisputeID)
        {
            string postingno = DateTime.Now.ToString("ddMMyyHHmmss"); 
            
            try
            {
                DataTable dt = new DataTable();
                DataTable dt2 = new DataTable();

                dt = settleentry.Gridpostingdispute(TxnUnqId, DisputeID);

               // dt2 = Convertdatatable(dt);
                postingno = DateTime.Now.ToString("ddMMyyHHmmss");
                Write("SingleCreditXML");
                XmlTextWriter xmlwriter = new XmlTextWriter(Server.MapPath(@"Files\Adjustment\Request\" + postingno + ".XML"), Encoding.UTF8);
                xmlwriter.Formatting = Formatting.Indented;
                xmlwriter.WriteStartDocument();
                string header = @"""http://schemas.xmlsoap.org/soap/envelope/""";
                header = header.Replace("\\", "").Replace("\"", "");
                xmlwriter.WriteStartElement("soapenv:Envelope");
                xmlwriter.WriteAttributeString("xmlns:soapenv", header);
                string rec = @"""http://temenos.com/RECON""";
                rec = rec.Replace("\\", "").Replace("\"", "");
                xmlwriter.WriteAttributeString("xmlns:rec", rec);
                string fun = "http://temenos.com/FUNDSTRANSFERBOAACTFRFTHPEBA";
                fun = fun.Replace("\\", "").Replace("\"", "");
                xmlwriter.WriteAttributeString("xmlns:fun", fun);
                xmlwriter.WriteElementString("soapenv:Header", "");
                xmlwriter.WriteStartElement("soapenv:Body");
                xmlwriter.WriteStartElement("rec:RECONB");
                xmlwriter.WriteStartElement("WebRequestCommon");
                //xmlwriter.WriteStartElement(text4);
                xmlwriter.WriteElementString("company", ConfigurationManager.AppSettings["company"]);
                xmlwriter.WriteElementString("password", ConfigurationManager.AppSettings["password"]);
                xmlwriter.WriteElementString("userName", ConfigurationManager.AppSettings["userName"]);
                xmlwriter.WriteEndElement();
                xmlwriter.WriteStartElement("OfsFunction");
                xmlwriter.WriteEndElement();
                xmlwriter.WriteStartElement("FUNDSTRANSFERBOAACTFRFTHPEBAType");
                xmlwriter.WriteAttributeString("id", "");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataTable dtt = new DataTable();
                        //Getaccno(dt2.Rows[i]["Column1"].ToString(), dt2.Rows[i]["Column2"].ToString(), ddlnetworkname.SelectedItem.Text);

                        xmlwriter.WriteElementString("fun:DEBITACCTNO", "ETB1506700010104");
                        xmlwriter.WriteElementString("fun:DEBITCURRENCY", "ETB");
                        xmlwriter.WriteElementString("fun:DEBITAMOUNT", dt.Rows[i]["TXN_AMOUNT"].ToString());
                        xmlwriter.WriteElementString("fun:DEBITVALUEDATE", "");
                        xmlwriter.WriteElementString("fun:DEBITTHEIRREF", dt.Rows[i]["ENS_STATUS"].ToString());
                        xmlwriter.WriteElementString("fun:CREDITTHEIRREF", dt.Rows[i]["ENS_STATUS"].ToString());
                        xmlwriter.WriteElementString("fun:CREDITACCTNO", dt.Rows[i]["ACC_NO"].ToString());
                        xmlwriter.WriteElementString("fun:CREDITCURRENCY", "ETB");
                        xmlwriter.WriteElementString("fun:CREDITAMOUNT", dt.Rows[i]["TXN_AMOUNT"].ToString());
                        xmlwriter.WriteElementString("fun:CREDITVALUEDATE", "");
                        debitacc = "ETB1506700010104";
                    creditacc=dt.Rows[i]["ACC_NO"].ToString();
                    txnamt=dt.Rows[i]["TXN_AMOUNT"].ToString();
                  
                }
                xmlwriter.WriteStartElement("fun:gORDERINGCUST");
                xmlwriter.WriteAttributeString("g", "1");
                xmlwriter.WriteElementString("fun:ORDERINGCUST", Session["UserName"].ToString());
                xmlwriter.WriteEndElement();
                xmlwriter.WriteEndElement();
                xmlwriter.WriteEndElement();
                xmlwriter.WriteEndElement();
                xmlwriter.WriteEndElement();
                xmlwriter.WriteEndDocument();
                xmlwriter.Flush();
                xmlwriter.Close();
                Write(" End SingleCreditXML");
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Qry = "INSERT INTO RECON_DIRECT_POSTING (POSTING_ID,POSTING_FILENAME,TXN_DATE,NETWORK_NAME,STATUS,CREATED_USER,CREATED_DATE,ADJUST_TYPE,DEBIT_ACC_NO,CREDIT_AC_NO,TXN_AMOUNT) VALUES('" + postingno + "','" + postingno + ".XML',SYSDATE,'','PENDING','" + Session["UserName"].ToString() + "',SYSDATE,'DISPUTE_POSTING_SINGLE','" + debitacc + "','" + creditacc + "','" + txnamt + "')";
                DAL.ExecuteDML(Qry, CommandType.Text);
                string Qry1 = "UPDATE RECON_CHARGEBACK SET POSTING_ID='" + postingno + "',POSTING_DATE=SYSDATE,POSTING_FILENAME='" + postingno + ".XML'  WHERE DISPUTE_ID in ('" + DisputeID + "' ) and TXN_UNIQUE_ID in ('" + TxnUnqId + "')";
                DAL.ExecuteDML(Qry1, CommandType.Text);
                ShowMsg("Posting file generated successfully");
              

            }
            catch (Exception ex)
            {
                if (File.Exists(Server.MapPath(@"Files\Adjustment\Request\" + postingno + ".XML")))
                {
                    // If file found, delete it    
                    File.Delete(Server.MapPath(@"Files\Adjustment\Request\" + postingno + ".XML"));
                    ShowMsg(ex.ToString());
                }
                Write(ex.ToString());
            }

        }

        private void BulkCreditXML(string TxnUnqId, string DisputeID)
        {
            string postingno = DateTime.Now.ToString("ddMMyyHHmmss"); 
            try
            {
                DataTable dt = new DataTable();
                DataTable dt2 = new DataTable();
                dt = settleentry.Gridpostingdispute(TxnUnqId, DisputeID);
                   
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                postingno = DateTime.Now.ToString("ddMMyyHHmmss");
                
                    Write(" Start BulkCreditXML");
                    string debitAcc = string.Empty;
                    string debitCurrency = string.Empty;
                    decimal debitAmmount = 0;
                    
                    debitAcc = "ETB1506700010104";
                    debitAmmount = Convert.ToDecimal(dt.Compute("sum(TXN_AMOUNT)", "").ToString());
                    Write("Test 1");
                    XmlTextWriter xmlwriter = new XmlTextWriter(Server.MapPath(@"Files\Adjustment\Request\" + postingno + ".XML"), Encoding.UTF8);
                    Write("Test 2");
                    xmlwriter.Formatting = Formatting.Indented;
                    Write("Test 3");
                    xmlwriter.WriteStartDocument();
                    Write("Test 4");
                    string header = @"""http://schemas.xmlsoap.org/soap/envelope/""";
                    header = header.Replace("\\", "").Replace("\"", "");
                    xmlwriter.WriteStartElement("soapenv:Envelope");
                    xmlwriter.WriteAttributeString("xmlns:soapenv", header);
                    string rec = @"""http://temenos.com/RECON""";
                    rec = rec.Replace("\\", "").Replace("\"", "");
                    xmlwriter.WriteAttributeString("xmlns:rec", rec);

                    string fun = "http://temenos.com/FTBULKCREDITACBOABULKCR2";
                    fun = fun.Replace("\\", "").Replace("\"", "");
                    xmlwriter.WriteAttributeString("xmlns:ftb", fun);
                    xmlwriter.WriteElementString("soapenv:Header", "");


                    xmlwriter.WriteStartElement("soapenv:Body");
                    xmlwriter.WriteStartElement("rec:RECON");
                    //xmlwriter.WriteStartElement("rec:RECON_Validate");
                    xmlwriter.WriteStartElement("WebRequestCommon");
                    xmlwriter.WriteElementString("company", ConfigurationManager.AppSettings["company"]);
                    xmlwriter.WriteElementString("password", ConfigurationManager.AppSettings["password"]);
                    xmlwriter.WriteElementString("userName", ConfigurationManager.AppSettings["userName"]);
                    xmlwriter.WriteEndElement();
                    xmlwriter.WriteStartElement("OfsFunction");
                    xmlwriter.WriteEndElement();
                    xmlwriter.WriteStartElement("FTBULKCREDITACBOABULKCR2Type");
                    xmlwriter.WriteAttributeString("id", "");
                    xmlwriter.WriteElementString("ftb:TRANSACTIONTYPE", "AC");
                    xmlwriter.WriteElementString("ftb:DRACCOUNT", debitAcc);
                    xmlwriter.WriteElementString("ftb:DRCURRENCY", debitCurrency);
                    xmlwriter.WriteElementString("ftb:DRAMOUNT", debitAmmount.ToString());
                    xmlwriter.WriteElementString("ftb:DRVALUEDATE", "");
                    xmlwriter.WriteStartElement("ftb:gCRACCOUNT");
                    xmlwriter.WriteAttributeString("g", "1");
                    int i = 0;
                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        ++i;
                        xmlwriter.WriteStartElement("ftb:mCRACCOUNT");
                        xmlwriter.WriteAttributeString("m", "" + i + "");
                        xmlwriter.WriteElementString("ftb:CRACCOUNT", dt.Rows[j]["ACC_NO"].ToString());
                        xmlwriter.WriteElementString("ftb:CRAMOUNT", dt.Rows[j]["TXN_AMOUNT"].ToString());
                        xmlwriter.WriteElementString("ftb:OFSGENID", dt.Rows[j]["ENS_STATUS"].ToString());
                        xmlwriter.WriteEndElement();

                        
                    }
                    xmlwriter.WriteEndElement();
                    xmlwriter.WriteElementString("ftb:PROCESSINGDATE", "");
                    xmlwriter.WriteStartElement("ftb:gOVERRIDE");
                    xmlwriter.WriteAttributeString("g", "1");
                    xmlwriter.WriteElementString("ftb:OVERRIDE", "");
                    xmlwriter.WriteEndElement();
                    xmlwriter.WriteEndElement();
                    xmlwriter.WriteEndElement();
                    xmlwriter.WriteEndElement();
                    xmlwriter.WriteEndElement();
                    Write("Test 5");
                    xmlwriter.WriteEndDocument();
                    Write("Test 6");
                    xmlwriter.Flush();
                    Write("Test 7");
                    xmlwriter.Close();
                    Write("Test 8");
                   
                    Write(" End BulkCreditXML");
                    string Qry = "INSERT INTO RECON_DIRECT_POSTING (POSTING_ID,POSTING_FILENAME,TXN_DATE,NETWORK_NAME,STATUS,CREATED_USER,CREATED_DATE,ADJUST_TYPE,DEBIT_ACC_NO,CREDIT_AC_NO,TXN_AMOUNT) VALUES('" + postingno + "','" + postingno + ".XML',SYSDATE,'','PENDING','" + Session["UserName"].ToString() + "',SYSDATE,'DISPUTE_POSTING_BULK','" + debitAcc + "','','" + debitAmmount + "')";
                    DAL.ExecuteDML(Qry, CommandType.Text);
                    string Qry1 = "UPDATE RECON_CHARGEBACK SET POSTING_ID='" + postingno + "',POSTING_DATE=SYSDATE,POSTING_FILENAME='" + postingno + ".XML'  WHERE DISPUTE_ID in ('" + DisputeID + "' ) and TXN_UNIQUE_ID in ('" + TxnUnqId + "')";
                    DAL.ExecuteDML(Qry1, CommandType.Text);
                    //SaveTxn(dt, debitAcc);
                    ShowMsg("Posting file generated successfully");
                    Write("Test 9");

                
            }
            catch (Exception ex)
            {
                if (File.Exists(Server.MapPath(@"Files\Adjustment\Request\" + postingno + ".XML")))
                {
                    // If file found, delete it    
                    File.Delete(Server.MapPath(@"Files\Adjustment\Request\" + postingno + ".XML"));

                }
                Write(ex.ToString());
                Write("Test 10");
            }
        }
        protected void btnftrefnum_Click(object sender, EventArgs e)
        {
            acv.AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), PageName, "Dispute Update Event Started");
            Manipulate("UPFTREFNUM");
            acv.AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), PageName, "Dispute Update Event Started Event Completed");
            txtftrefnum.Text = "";
        }

        protected void Btnexport_Click(object sender, EventArgs e)
        {
            char quates = '\'';
            Response.ClearContent();
            Response.Buffer = true;
            DataTable dt = new DataTable();
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "Dispute Registration Status_" + ddlDisputeStatus.SelectedItem.Text + "_" + ddltxntype.SelectedItem.Text + ".xls" + "\""));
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