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
using iTextSharp.text.html.simpleparser;



namespace StarRecon
{
    public partial class Task_ManualReconcile : System.Web.UI.Page
    {
        BL_Task_Manual_Reconcile objManRec = new BL_Task_Manual_Reconcile();
        BL_DisputeManagement objDispute = new BL_DisputeManagement();
        BL_ComplaintRegister objComplaint = new BL_ComplaintRegister();
        ActivityLog acv = new ActivityLog();
        string EJViewerPath = HttpContext.Current.Server.MapPath(@"Files\EJViewer\");
        string PageName = "Manual Reconciliation";
        string SeqNo = string.Empty, Pan = string.Empty, RefNum = string.Empty, TxnDate = string.Empty, TraceNo = string.Empty, TxnUnqId = string.Empty, AlertMsg = string.Empty;
        string TerminalID = string.Empty;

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
                objManRec.SetTxnViewerKeyToSession(Session["FinId"].ToString());
                HtmlGenericControl DivContent = (HtmlGenericControl)Master.FindControl("DivMasterContent");
                DivContent.Style.Add("height", "680px");
                objManRec.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), PageName, "Manual Reconciliation Page Loaded");
                objManRec.BindChildBank(ddlBankType, Session["FinId"].ToString(), PageName, false);
                objManRec.BindManualTxnType(ddlTransactionType);
                objManRec.BindCardtype(ddlcardtype, Session["FinId"].ToString(), PageName);
                objManRec.BindDevicetype(ddlDeviceType, Session["FinId"].ToString(), PageName);
                objManRec.BindFileType(ddlFileType, Session["FinId"].ToString(), PageName);
                objManRec.BindNetwork(ddlNetworkName, Session["FinId"].ToString(), PageName);
                objManRec.BindTransactionNature(ddlTransactionNature, Session["FinId"].ToString(), PageName);
                objManRec.BindTerminalId(chkTerminalId, Session["FinId"].ToString(), Session["UserName"].ToString(), PageName);
                objManRec.BindFilterNos(gvFilterNos);
                objManRec.BindEntityMergedNetwork(ddlTxnSearchFrm, Session["FinId"].ToString(), PageName);
                gvTxnPresentAbsent.DataSource = objManRec.BindEntityMergedNetwork(Session["FinId"].ToString(), PageName);
                gvTxnPresentAbsent.DataBind();
                gvResponseCode.DataSource = objManRec.BindEntityMergedNetwork(Session["FinId"].ToString(), PageName);
                gvResponseCode.DataBind();
                objManRec.BindReasonCode(ddlRemarks, Session["FinId"].ToString(), PageName);
                ddlRemarks.Items.RemoveAt(0);
                ddlRemarks.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select Remarks--", "0"));
                ddlRemarks.Items.Add("OTHERS");
                //Filter(1);
                UserMode.Value = Session["Mode"].ToString();
                if (Session["Mode"].ToString() == "C")
                {

                    btnMatchTxn.Text = "Authorize";
                    DeauthBtn.Visible = true;

                }

            }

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
            Filter(1);
        }
        protected void btnCBSave_Click(object sender, EventArgs e)
        {
            BulkRaiseDispute();
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {

        }
        private void Filter(int PageIndex)
        {

            objManRec.TxnFromDate = txtStartTxnDate.Text.Trim();
            objManRec.TxnToDate = txtEndTxnDate.Text.Trim();
            objManRec.RegisterFromDate = txtStartRegisterDate.Text.Trim();
            objManRec.RegisterToDate = txtEndRegisterDate.Text.Trim();
            objManRec.TxnFromTime = txtTxnStartTime.Text.Trim();
            objManRec.TxnToTime = txtTxnEndTime.Text.Trim();
            objManRec.TxnType = ddlTransactionType.SelectedValue.Trim();
            objManRec.Devicetype = ddlDeviceType.SelectedItem.Text;
            objManRec.CHN = txtCHN.Text.Trim();
            objManRec.AcqIss = ddlFileType.SelectedValue.Trim();
            objManRec.NetworkName = ddlNetworkName.SelectedItem.Text.Trim();
            objManRec.TxnNature = ddlTransactionNature.SelectedValue.Trim();
            objManRec.TxnSearchFrom = ddlTxnSearchFrm.SelectedValue.Trim();
            objManRec.TxnSearchFrmName = ddlTxnSearchFrm.SelectedItem.Text.Trim();
            objManRec.Txndatatype = ddldatatype.SelectedValue.Trim();
            objManRec.Cardtype = ddlcardtype.SelectedValue.Trim();
            
            //Getting Checked Terminal Id 
            List<string> ResTerminalId = (from item in chkTerminalId.Items.Cast<System.Web.UI.WebControls.ListItem>()
                                          where item.Selected
                                          select item.Value).ToList();
            objManRec.TerminalId = string.Join(",", ResTerminalId);
            //Filter Various Numbers
            for (int i = 0; i < gvFilterNos.Rows.Count; i++)
            {
                GridViewRow grFilterRow = gvFilterNos.Rows[i];
                TextBox FieldVal = (TextBox)grFilterRow.Cells[1].FindControl("txtFieldValue");
                if (FieldVal.Text.Trim() != "")
                {
                    if (objManRec.Nos != "")
                        objManRec.Nos = objManRec.Nos + "|" + grFilterRow.Cells[0].Text.Replace("&nbsp;", "") + "~" + FieldVal.Text.Trim();
                    else
                        objManRec.Nos = grFilterRow.Cells[0].Text.Replace("&nbsp;", "") + "~" + FieldVal.Text.Trim();
                }
            }
            //Txn Present or Absent
            objManRec.TxnPresentAbsent = string.Empty;
            for (int i = 0; i < gvTxnPresentAbsent.Rows.Count; i++)
            {
                GridViewRow grFilterRow = gvTxnPresentAbsent.Rows[i];
                DropDownList ddlVal = (DropDownList)grFilterRow.Cells[2].FindControl("ddlTxnPresentAbsent");
                if (ddlVal.SelectedValue != "0")
                {
                    if (grFilterRow.Cells[1].Text == "ATM/POS")
                    {
                        grFilterRow.Cells[1].Text = "ATM";
                    }
                    else if (grFilterRow.Cells[1].Text == "MEMBER/NOSTRO")
                    {
                        grFilterRow.Cells[1].Text = "MEMBER";
                    }
                    if (objManRec.TxnPresentAbsent != "")
                        objManRec.TxnPresentAbsent = objManRec.TxnPresentAbsent + "|" + grFilterRow.Cells[1].Text.Replace("&nbsp;", "") + "~" + ddlVal.SelectedValue.Trim();
                    else
                        objManRec.TxnPresentAbsent = grFilterRow.Cells[1].Text.Replace("&nbsp;", "") + "~" + ddlVal.SelectedValue.Trim();
                    if (grFilterRow.Cells[1].Text == "ATM")
                    {
                        grFilterRow.Cells[1].Text = "ATM/POS";
                    }
                    else if (grFilterRow.Cells[1].Text == "MEMBER")
                    {
                        grFilterRow.Cells[1].Text = "MEMBER/NOSTRO";
                    }
                }
            }
            //Txn Response Code
            //for (int i = 0; i < gvResponseCode.Rows.Count; i++)
            //{
            //    GridViewRow grFilterRow = gvResponseCode.Rows[i];
            //    TextBox txtVal = (TextBox)grFilterRow.Cells[3].FindControl("txtResposeCode");
            //    if (txtVal.Text.Trim() != "")
            //    {
            //        if (objManRec.TxnResponseCode != "")
            //            objManRec.TxnResponseCode = objManRec.TxnResponseCode + "|" + grFilterRow.Cells[1].Text.Replace("&nbsp;", "") + "~" + txtVal.Text.Trim();
            //        else
            //            objManRec.TxnResponseCode = grFilterRow.Cells[1].Text.Replace("&nbsp;", "") + "~" + txtVal.Text.Trim();
            //    }
            //}


            for (int i = 0; i < gvResponseCode.Rows.Count; i++)
            {

                GridViewRow gvResCode = gvResponseCode.Rows[i];
                DropDownList ResponseType = (DropDownList)gvResCode.Cells[2].FindControl("ddlResponseType");
                if (ResponseType.SelectedValue != "0")
                {
                    if (objManRec.TxnResponseCode != "")
                        objManRec.TxnResponseCode = objManRec.TxnResponseCode + "$" + gvResCode.Cells[1].Text.Replace("&nbsp;", "") + "|" + ResponseType.SelectedValue.Trim();
                    else
                        objManRec.TxnResponseCode = gvResCode.Cells[1].Text.Replace("&nbsp;", "") + "|" + ResponseType.SelectedValue.Trim();
                }
            }

            //Txn Response Code
            for (int i = 0; i < gvResponseCode.Rows.Count; i++)
            {
                GridViewRow grFilterRow = gvResponseCode.Rows[i];
                TextBox txtVal = (TextBox)grFilterRow.Cells[3].FindControl("txtResposeCode");
                if (txtVal.Text.Trim() != "")
                {
                    if (objManRec.TxnResponseCode != "" && objManRec.TxnResponseCode != null)
                        objManRec.TxnResponseCode = objManRec.TxnResponseCode + "|" + grFilterRow.Cells[1].Text.Replace("&nbsp;", "") + "~" + txtVal.Text.Trim();
                    else
                        objManRec.TxnResponseCode = grFilterRow.Cells[1].Text.Replace("&nbsp;", "") + "~" + txtVal.Text.Trim();
                }
            }


            int RecCnt = 0;

            objManRec.BindTxnRootGrid(gvTxn, HttpContext.Current.Session["FinId"].ToString(), ddlBankType.SelectedItem.Value, PageIndex, Convert.ToInt32(ddlPageSize.SelectedValue), out RecCnt, Session["Mode"].ToString());
            PopulatePager(RecCnt, PageIndex);
            lblcount.Text = RecCnt.ToString();

            gvChildTxn.DataSource = null;
            gvChildTxn.DataBind();
            gvTxnDisputeStatus.DataSource = null;
            gvTxnDisputeStatus.DataBind();
            spanTxnStatus.InnerText = string.Empty;
            //BindChildGrid(string.Empty, string.Empty, string.Empty, string.Empty);
        }
        protected void gvTxn_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }
        protected void gvChildTxn_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            e.Row.Cells[0].Style.Add("display", "none");
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.Cells[1].Text.Replace("&nbsp;", "") == Session["EJ_VIEWER_KEY"].ToString())
                {
                    //Session["EJFilter"] = e.Row.Cells[2].Text.Replace("&nbsp;", "") + "|" + e.Row.Cells[5].Text.Replace("&nbsp;", "") + "|" + e.Row.Cells[10].Text.Replace("&nbsp;", "") + "|" + e.Row.Cells[4].Text.Replace("&nbsp;", "");
                    Session["EJSrc"] = e.Row.Cells[3].Text.Replace("&nbsp;", "") + "|" + e.Row.Cells[6].Text.Replace("&nbsp;", "") + "|" + e.Row.Cells[4].Text.Replace("&nbsp;", "") + "|" + e.Row.Cells[5].Text.Replace("&nbsp;", "");

                    btnEJViewer.Visible = false;
                    BtnEJSource.Visible = true;
                }
            }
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
                    SeqNo = grRow.Cells[5].Text.Replace("&nbsp;", "");
                    Pan = grRow.Cells[2].Text.Replace("&nbsp;", "");
                    TxnDate = grRow.Cells[3].Text.Replace("&nbsp;", "");
                    RefNum = grRow.Cells[4].Text.Replace("&nbsp;", "");
                    BindChildGrid(SeqNo, Pan, TxnDate, RefNum);
                    break;
                }
            }

        }
        protected void ddlResponseType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddl = (DropDownList)sender;
            GridViewRow row = (GridViewRow)ddl.NamingContainer;
            TextBox txt = (TextBox)row.FindControl("txtResposeCode");
            txt.Text = "";
            if (ddl.SelectedValue != "0")
                txt.Text = objManRec.GetResponseCode(Session["FinId"].ToString(), row.Cells[0].Text.Replace("&nbsp;", ""), ddl.SelectedValue);

        }
        protected void ddlBankType_SelectedIndexChanged(object sender, EventArgs e)
        {
            objManRec.SetTxnViewerKeyToSession(ddlBankType.SelectedItem.Value.ToString());
            objManRec.BindManualTxnType(ddlTransactionType);
            objManRec.BindFileType(ddlFileType, ddlBankType.SelectedItem.Value.ToString(), PageName);
            objManRec.BindNetwork(ddlNetworkName, ddlBankType.SelectedItem.Value.ToString(), PageName);
            objManRec.BindTransactionNature(ddlTransactionNature, ddlBankType.SelectedItem.Value.ToString(), PageName);
            objManRec.BindTerminalId(chkTerminalId, ddlBankType.SelectedItem.Value.ToString(), Session["UserName"].ToString(), PageName);
            objManRec.BindFilterNos(gvFilterNos);
            objManRec.BindEntityMergedNetwork(ddlTxnSearchFrm, ddlBankType.SelectedItem.Value.ToString(), PageName);
            gvTxnPresentAbsent.DataSource = objManRec.BindEntityMergedNetwork(ddlBankType.SelectedItem.Value.ToString(), PageName);
            gvTxnPresentAbsent.DataBind();
            gvResponseCode.DataSource = objManRec.BindEntityMergedNetwork(ddlBankType.SelectedItem.Value.ToString(), PageName);
            gvResponseCode.DataBind();

            objManRec.BindReasonCode(ddlRemarks, ddlBankType.SelectedItem.Value.ToString(), PageName);
            ddlRemarks.Items.RemoveAt(0);
            ddlRemarks.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select Remarks--", "0"));
            ddlRemarks.Items.Add("OTHERS");
            //Filter(1);
        }
        protected void ddlTransactionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //    int gvHasRows = gvTxn.Rows.Count;
            //    if (gvHasRows > 0)
            //    {
            //        gvTxn.Columns.Clear();
            //        gvTxn.DataBind();
            //    }

            //gvTxn.DataSource = null;
            //gvTxn.DataBind();
            Filter(1);
            switch (ddlTransactionType.SelectedValue)
            {
                case "1":
                    //btnRaiseCHBK.Visible = true;
                    btnrject.Visible = false;
                    btnEJViewer.Visible = false;
                    btnAcceptCHBK.Visible = false;
                    btnRejectCHBK.Visible = false;
                    btnMatchTxn.Visible = false;
                    btnAcceptPreArb.Visible = false;
                    btnRepresentPreArb.Visible = false;
                    btnAcceptGoodFaith.Visible = false;
                    btnRepresentGoodFaith.Visible = false;
                    btnCreditAdj.Visible = false;
                    btnDebitAdj.Visible = false;
                    btnCreditCustomer.Visible = false;
                    btnDebitCustomer.Visible = false;
                    btnAcceptComplaints.Visible = false;
                    btnRejectComplaints.Visible = false;
                    tdUpEjLog.Visible = false;
                    tdUpCashTally.Visible = false;
                    tdUpFCR.Visible = false;
                    break;
                case "2":
                    //btnRaiseCHBK.Visible = false;
                    btnrject.Visible = false;
                    btnEJViewer.Visible = false;
                    btnMatchTxn.Visible = true;
                    btnAcceptCHBK.Visible = false;
                    btnRejectCHBK.Visible = false;
                    btnAcceptPreArb.Visible = false;
                    btnRepresentPreArb.Visible = false;
                    btnAcceptGoodFaith.Visible = false;
                    btnRepresentGoodFaith.Visible = false;
                    btnCreditAdj.Visible = false;
                    btnDebitAdj.Visible = false;
                    btnCreditCustomer.Visible = false;
                    btnDebitCustomer.Visible = false;
                    btnAcceptComplaints.Visible = false;
                    btnRejectComplaints.Visible = false;
                    tdUpEjLog.Visible = false;
                    tdUpCashTally.Visible = false;
                    tdUpFCR.Visible = false;
                    if (ddlNetworkName.SelectedItem.Text == "CHEQUE" || ddlNetworkName.SelectedItem.Text == "RTGS")
                    {
                        btnrject.Visible = true;
                    }
                    break;
                case "3":
                    btnrject.Visible = false;
                    btnAcceptComplaints.Visible = true;
                    btnRejectComplaints.Visible = true;
                    btnEJViewer.Visible = false;
                    btnAcceptCHBK.Visible = false;
                    btnRejectCHBK.Visible = false;
                    btnMatchTxn.Visible = false;
                    btnAcceptPreArb.Visible = false;
                    btnRepresentPreArb.Visible = false;
                    btnAcceptGoodFaith.Visible = false;
                    btnRepresentGoodFaith.Visible = false;
                    btnCreditAdj.Visible = false;
                    btnDebitAdj.Visible = false;
                    btnCreditCustomer.Visible = false;
                    btnDebitCustomer.Visible = false;
                    //btnRaiseCHBK.Visible = false;
                    tdUpEjLog.Visible = false;
                    tdUpCashTally.Visible = false;
                    tdUpFCR.Visible = false;
                    break;
                case "4":
                    btnrject.Visible = false;
                    btnAcceptCHBK.Visible = true;
                    btnRejectCHBK.Visible = true;
                    btnEJViewer.Visible = false;
                    btnMatchTxn.Visible = false;
                    btnAcceptPreArb.Visible = false;
                    btnRepresentPreArb.Visible = false;
                    btnAcceptGoodFaith.Visible = false;
                    btnRepresentGoodFaith.Visible = false;
                    btnCreditAdj.Visible = false;
                    btnDebitAdj.Visible = false;
                    btnCreditCustomer.Visible = false;
                    btnDebitCustomer.Visible = false;
                    btnAcceptComplaints.Visible = false;
                    btnRejectComplaints.Visible = false;
                    //btnRaiseCHBK.Visible = false;
                    tdUpEjLog.Visible = true;
                    tdUpCashTally.Visible = false;
                    tdUpFCR.Visible = false;
                    break;
                case "5":
                    btnrject.Visible = false;
                    btnCreditAdj.Visible = false;
                    btnDebitAdj.Visible = true;
                    btnEJViewer.Visible = false;
                    btnAcceptCHBK.Visible = false;
                    btnRejectCHBK.Visible = false;
                    btnMatchTxn.Visible = false;
                    btnAcceptPreArb.Visible = false;
                    btnRepresentPreArb.Visible = false;
                    btnAcceptGoodFaith.Visible = false;
                    btnRepresentGoodFaith.Visible = false;
                    btnCreditCustomer.Visible = false;
                    btnDebitCustomer.Visible = false;
                    btnAcceptComplaints.Visible = false;
                    btnRejectComplaints.Visible = false;
                    //btnRaiseCHBK.Visible = false;
                    tdUpEjLog.Visible = false;
                    tdUpCashTally.Visible = false;
                    tdUpFCR.Visible = false;
                    break;
                case "6":
                    btnrject.Visible = false;
                    btnCreditAdj.Visible = true;
                    btnDebitAdj.Visible = false;
                    btnEJViewer.Visible = false;
                    btnAcceptCHBK.Visible = false;
                    btnRejectCHBK.Visible = false;
                    btnMatchTxn.Visible = false;
                    btnAcceptPreArb.Visible = false;
                    btnRepresentPreArb.Visible = false;
                    btnAcceptGoodFaith.Visible = false;
                    btnRepresentGoodFaith.Visible = false;
                    btnCreditCustomer.Visible = false;
                    btnDebitCustomer.Visible = false;
                    btnAcceptComplaints.Visible = false;
                    btnRejectComplaints.Visible = false;
                    //btnRaiseCHBK.Visible = false;
                    tdUpEjLog.Visible = false;
                    tdUpCashTally.Visible = false;
                    tdUpFCR.Visible = false;
                    break;
                case "7":
                    btnrject.Visible = false;
                    btnEJViewer.Visible = false;
                    btnCreditCustomer.Visible = true;
                    btnDebitCustomer.Visible = false;
                    btnCreditAdj.Visible = false;
                    btnDebitAdj.Visible = false;
                    btnAcceptCHBK.Visible = false;
                    btnRejectCHBK.Visible = false;
                    btnMatchTxn.Visible = false;
                    btnAcceptPreArb.Visible = false;
                    btnRepresentPreArb.Visible = false;
                    btnAcceptGoodFaith.Visible = false;
                    btnRepresentGoodFaith.Visible = false;
                    btnAcceptComplaints.Visible = false;
                    btnRejectComplaints.Visible = false;
                    //btnRaiseCHBK.Visible = false;
                    tdUpEjLog.Visible = false;
                    tdUpCashTally.Visible = false;
                    tdUpFCR.Visible = false;
                    break;
                case "8":
                    btnrject.Visible = false;
                    btnEJViewer.Visible = false;
                    btnCreditCustomer.Visible = false;
                    btnDebitCustomer.Visible = true;
                    btnCreditAdj.Visible = false;
                    btnDebitAdj.Visible = false;
                    btnAcceptCHBK.Visible = false;
                    btnRejectCHBK.Visible = false;
                    btnMatchTxn.Visible = false;
                    btnAcceptPreArb.Visible = false;
                    btnRepresentPreArb.Visible = false;
                    btnAcceptGoodFaith.Visible = false;
                    btnRepresentGoodFaith.Visible = false;
                    btnAcceptComplaints.Visible = false;
                    btnRejectComplaints.Visible = false;
                    //btnRaiseCHBK.Visible = false;
                    tdUpEjLog.Visible = false;
                    tdUpCashTally.Visible = false;
                    tdUpFCR.Visible = false;
                    break;
                case "9":
                    btnrject.Visible = false;
                    btnEJViewer.Visible = false;
                    btnAcceptPreArb.Visible = true;
                    btnRepresentPreArb.Visible = true;
                    btnCreditCustomer.Visible = false;
                    btnDebitCustomer.Visible = false;
                    btnCreditAdj.Visible = false;
                    btnDebitAdj.Visible = false;
                    btnAcceptCHBK.Visible = false;
                    btnRejectCHBK.Visible = false;
                    btnMatchTxn.Visible = false;
                    btnAcceptGoodFaith.Visible = false;
                    btnRepresentGoodFaith.Visible = false;
                    btnAcceptComplaints.Visible = false;
                    btnRejectComplaints.Visible = false;
                    //btnRaiseCHBK.Visible = false;
                    tdUpEjLog.Visible = true;
                    tdUpCashTally.Visible = true;
                    tdUpFCR.Visible = true;
                    break;
                case "10":
                    btnrject.Visible = false;
                    btnEJViewer.Visible = false;
                    btnAcceptGoodFaith.Visible = true;
                    btnRepresentGoodFaith.Visible = true;
                    btnAcceptPreArb.Visible = false;
                    btnRepresentPreArb.Visible = false;
                    btnCreditCustomer.Visible = false;
                    btnDebitCustomer.Visible = false;
                    btnCreditAdj.Visible = false;
                    btnDebitAdj.Visible = false;
                    btnAcceptCHBK.Visible = false;
                    btnRejectCHBK.Visible = false;
                    btnMatchTxn.Visible = false;
                    btnAcceptComplaints.Visible = false;
                    btnRejectComplaints.Visible = false;
                    //btnRaiseCHBK.Visible = false;
                    tdUpEjLog.Visible = true;
                    tdUpCashTally.Visible = false;
                    tdUpFCR.Visible = false;
                    break;
                default:
                    btnrject.Visible = false;
                    btnMatchTxn.Visible = false;
                    btnAcceptCHBK.Visible = false;
                    btnRejectCHBK.Visible = false;
                    btnAcceptPreArb.Visible = false;
                    btnRepresentPreArb.Visible = false;
                    btnAcceptGoodFaith.Visible = false;
                    btnRepresentGoodFaith.Visible = false;
                    btnCreditAdj.Visible = false;
                    btnDebitAdj.Visible = false;
                    btnCreditCustomer.Visible = false;
                    btnDebitCustomer.Visible = false;
                    btnAcceptComplaints.Visible = false;
                    btnRejectComplaints.Visible = false;
                    btnEJViewer.Visible = false;
                    //btnRaiseCHBK.Visible = false;
                    tdUpEjLog.Visible = false;
                    tdUpCashTally.Visible = false;
                    tdUpFCR.Visible = false;
                    break;
            }

        }


        private void BindChildGrid(string SeqNo, string Pan, string TxnDate, string Refnum)
        {
            try
            {

                DataSet DS = objManRec.GetTxnChildGrid(HttpContext.Current.Session["FinId"].ToString(), ddlBankType.SelectedItem.Value, SeqNo, Pan, TxnDate, Refnum);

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
                gvTxnDisputeStatus.DataSource = DS.Tables[1];
                gvTxnDisputeStatus.DataBind();
                if (DS.Tables[2].Rows.Count > 0)
                {
                    spanTxnStatus.InnerHtml = DS.Tables[2].Rows[0]["TxnStatus"].ToString();
                    ddlRemarks.ClearSelection();
                    if (ddlRemarks.Items.FindByText(DS.Tables[2].Rows[0]["Remarks"].ToString()) != null)
                        ddlRemarks.Items.FindByText(DS.Tables[2].Rows[0]["Remarks"].ToString()).Selected = true;
                    else
                    {
                        ddlRemarks.Items.FindByText("OTHERS").Selected = true;
                        txtRemarks.Text = DS.Tables[2].Rows[0]["Remarks"].ToString();
                    }


                    //Only for oracle Server added by Sasi
                    //int Count = DS.Tables[0].Rows.Count;
                    //string Row1 = string.Empty;
                    //string Row2 = string.Empty;
                    //string Row3 = string.Empty;
                    //switch (Count)
                    //{

                    //    case 1:


                    //        if (DS.Tables[0].Rows[0].ItemArray[17].ToString() == "0")
                    //            Row1 = "  <span style='font-size:200%; color:black'>" + DS.Tables[0].Rows[0].ItemArray[1].ToString() + " [Success] " + "</span>";
                    //        else
                    //            Row1 = "  <span style='font-size:200%; color:black'>" + DS.Tables[0].Rows[0].ItemArray[1].ToString() + " [UnSuccess] " + "</span>";
                    //        spanTxnStatus.InnerHtml = Row1;
                    //        break;

                    //    case 2:

                    //        if ((DS.Tables[0].Rows[0].ItemArray[17].ToString() == "0" || DS.Tables[0].Rows[0].ItemArray[17].ToString() == ""))
                    //            Row1 = "  <span style='font-size:200%; color:black'> Transaction Present in  " + DS.Tables[0].Rows[0].ItemArray[0].ToString() + " [Success] " + "</span>";
                    //        else
                    //            Row1 = "  <span style='font-size:200%; color:black'> Transaction Present in  " + DS.Tables[0].Rows[0].ItemArray[0].ToString() + " [UnSuccess] " + "</span>";
                    //        if ((DS.Tables[0].Rows[1].ItemArray[17].ToString() == "0" || DS.Tables[0].Rows[1].ItemArray[17].ToString() == ""))
                    //            Row2 = "  <span style='font-size:200%; color:black'>  " + DS.Tables[0].Rows[1].ItemArray[0].ToString() + " [Success] " + "</span>";
                    //        else
                    //            Row2 = "  <span style='font-size:200%; color:black'>  " + DS.Tables[0].Rows[1].ItemArray[0].ToString() + " [UnSuccess] " + "</span>";
                    //        spanTxnStatus.InnerHtml = "" + Row1 + " <span style='font-size:200%; color:black'> AND </span> " + Row2;
                    //        break;

                    //    case 3:

                    //        if (DS.Tables[0].Rows[0].ItemArray[17].ToString() == "0" || DS.Tables[0].Rows[0].ItemArray[17].ToString() == "")
                    //            Row1 = "  <span style='font-size:200%; color:black'>  Transaction Present in " + DS.Tables[0].Rows[0].ItemArray[1].ToString() + " Success" + "</span>";
                    //        else
                    //            Row1 = "  <span style='font-size:200%; color:black'> Transaction Present in  " + DS.Tables[0].Rows[0].ItemArray[1].ToString() + " [UnSuccess]" + "</span>";
                    //        if (DS.Tables[0].Rows[1].ItemArray[17].ToString() == "0" || DS.Tables[0].Rows[1].ItemArray[17].ToString() == "")
                    //            Row2 = "  <span style='font-size:200%; color:black'>  Transaction Present in " + DS.Tables[0].Rows[1].ItemArray[1].ToString() + "  [Success]" + "</span>";
                    //        else
                    //            Row2 = "  <span style='font-size:200%; color:black'> Transaction Present in  " + DS.Tables[0].Rows[1].ItemArray[1].ToString() + " [UnSuccess]" + "</span>";
                    //        if (DS.Tables[0].Rows[2].ItemArray[17].ToString() == "0" || DS.Tables[0].Rows[2].ItemArray[17].ToString() == "")
                    //            Row3 = "  <span style='font-size:200%; color:black'>  Transaction Present in" + DS.Tables[0].Rows[2].ItemArray[1].ToString() + "  [Success]" + "</span>";
                    //        else
                    //            Row3 = "  <span style='font-size:200%; color:black'> Transaction Present in" + DS.Tables[0].Rows[2].ItemArray[1].ToString() + "[UnSuccess]" + "</span>";
                    //        spanTxnStatus.InnerHtml = Row1 + "  <span style='font-size:200%; color:black'> AND </span>  " + Row2 + "  <span style='font-size:200%; color:black'> AND </span>  " + Row3;
                    //        break;
                    //}

                }
            }
            catch (Exception ex)
            {
                objManRec.Write("Exception in manaul Reconciliation screen" + ex.ToString());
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
        //ChargeBack
        protected void btnRaiseCHBK_Click(object sender, EventArgs e)
        {
            Manipulate("ICHBK");
        }
        protected void btnAcceptCHBK_Click(object sender, EventArgs e)
        {
            Manipulate("ACB");
        }
        protected void btnRejectCHBK_Click(object sender, EventArgs e)
        {
            Manipulate("RCB");
        }
        //Proactive OFFUS
        protected void btnCreditAdj_Click(object sender, EventArgs e)
        {
            tdDisputeHeader.InnerText = "Credit Adjustment";
            Manipulate("CRADJ");
        }
        protected void btnDebitAdj_Click(object sender, EventArgs e)
        {
            tdDisputeHeader.InnerText = "Debit Adjustment";
            Manipulate("DRADJ");
        }
        //Proactive ONUS
        protected void btnCreditCustomer_Click(object sender, EventArgs e)
        {
            BulkRaiseProActiveComplaint("PROCR");
        }
        protected void btnDebitCustomer_Click(object sender, EventArgs e)
        {
            BulkRaiseProActiveComplaint("PRODR");
        }
        //Complaints
        protected void btnAcceptComplaints_Click(object sender, EventArgs e)
        {
            Manipulate("AC");
        }
        protected void btnRejectComplaints_Click(object sender, EventArgs e)
        {
            Manipulate("RC");
        }
        //Good Faith
        protected void btnAcceptGoodFaith_Click(object sender, EventArgs e)
        {
            Manipulate("AG");
        }
        protected void btnRepresentGoodFaith_Click(object sender, EventArgs e)
        {
            Manipulate("RG");
        }
        //PreArbitration
        protected void btnAcceptPreArb_Click(object sender, EventArgs e)
        {
            Manipulate("AP");
        }
        protected void btnRepresentPreArb_Click(object sender, EventArgs e)
        {
            Manipulate("RP");
        }
        //Ej Source

        string ExtractDate = string.Empty;
        string Filename = string.Empty;
        //Session["Filename"] = "";
        //Session["Filepath"] = "";    
        protected void BtnEJSource_Click(object sender, EventArgs e)
        {
            try
            {
                string Query = string.Empty;               
                string TerminalType = string.Empty;
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string[] FilterArr = Session["EJSrc"].ToString().Split('|');
                objComplaint.Write(FilterArr[1].ToString());
                objComplaint.Write(FilterArr[2].ToString());
                objComplaint.Write(FilterArr[3].ToString());

                string UniqueId = string.Empty;
                for (int i = 0; i < gvChildTxn.Rows.Count; i++)
                {
                    GridViewRow grRow = gvChildTxn.Rows[i];
                    if (grRow.Cells[1].Text.Replace("&nbsp;", "") == Session["EJ_VIEWER_KEY"].ToString())
                    {
                        UniqueId = grRow.Cells[0].Text.Replace("&nbsp;", "");
                        break;
                    }
                }
                //Query="SELECT (select TXN_DATE from RECON_ATMEJ_matched_F2   WHERE PAN='" + FilterArr[0].ToString() + "' AND TXN_DATE =TO_DATE('" + FilterArr[1].ToString() + "','DD-MM-YY') AND TERMINAL_ID='" + FilterArr[2].ToString() + "' AND TRACE_NO='" + FilterArr[3].ToString() + "') AS TXN_DATE,FILENAME FROM RECON_ATMEJ_DATA_F2 A where TXN_UNIQUE_ID in (select TXN_UNIQUE_ID from RECON_ATMEJ_matched_F2 B   WHERE PAN='" + FilterArr[0].ToString() + "' AND TXN_DATE =TO_DATE('" + FilterArr[1].ToString() + "','DD-MM-YY') AND TERMINAL_ID='" + FilterArr[2].ToString() + "' AND TRACE_NO='" + FilterArr[3].ToString() + "')";
                Query = "select FNAME,FDATE from  RECON_EXTRACTINFO where UPLOAD_FNAME in (SELECT FILENAME FROM RECON_ATM_DATA_F2 WHERE TXN_UNIQUE_ID IN  (SELECT TXN_UNIQUE_ID  FROM RECON_ATM_matched_F2  WHERE PAN      ='" + FilterArr[0].ToString() + "' AND TXN_DATE   =TO_DATE('" + FilterArr[1].ToString() + "','DD-MM-YY') AND TERMINAL_ID='" + FilterArr[2].ToString() + "')AND FNAME LIKE'%" + FilterArr[2].ToString() + "%')";
                //Query = " SELECT  PROCESS_DATE,FILENAME FROM RECON_ATMEJ_DATA_F2 where TXN_UNIQUE_ID in (select TXN_UNIQUE_ID from RECON_ATMEJ_matched_F2   WHERE PAN='" + FilterArr[0].ToString() + "' AND TXN_DATE =TO_DATE('" + FilterArr[1].ToString() + "','DD-MM-YY') AND TERMINAL_ID='" + FilterArr[2].ToString() + "' AND TRACE_NO='" + FilterArr[3].ToString() + "')";

                objComplaint.Write(Query);
                OracleDataReader drEJSrc = DAL.ReturnReader(Query, CommandType.Text);
                if (drEJSrc.HasRows)
                {
                    if (drEJSrc.Read())
                    {
                        ExtractDate = drEJSrc["FDATE"].ToString();
                        Filename = drEJSrc["FNAME"].ToString();
                    }
                    drEJSrc.Close();
                    drEJSrc.Dispose();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('No Records Found...!')", true);
                    return;
                }
                string Filepath = Server.MapPath("Files\\Extraction\\ProcessedFiles\\" + Microsoft.VisualBasic.Strings.Format(Convert.ToDateTime(ExtractDate).Date, "dd-MMM-yy"));
                //int Vara = File.ReadAllText(Filepath +"\\"+ Filename).Contains("421458XXXXXX8258") ? 1 : 0;
                objComplaint.Write(Filepath);
                int counter = 0;
                string line;
                objComplaint.Write(Filepath + "\\" + Filename);
                Session["Filename"] = Filename;
                Session["Filepath"] = Filepath;
                Session["ExtractDate"] = ExtractDate;
                // Read the file and display it line by line.
                StreamReader file = new StreamReader(Filepath + "\\" + Filename);

                string[] lines = File.ReadAllLines(Filepath + "\\" + Filename);
                int lineCount = File.ReadLines(Filepath + "\\" + Filename).Count();

                //Read the terminal type
                Query = "SELECT TERMINAL_MAKE from RECON_CONFIG_TERMINAL WHERE TERMINAL_ID='" + FilterArr[2].ToString() + "'";

                OracleDataReader DRTERMINAL_TYPE = DAL.ReturnReader(Query, CommandType.Text);
                if (DRTERMINAL_TYPE.HasRows)
                {
                    if (DRTERMINAL_TYPE.Read())
                    {
                        TerminalType = DRTERMINAL_TYPE["TERMINAL_MAKE"].ToString();
                    }
                    DRTERMINAL_TYPE.Close();
                    DRTERMINAL_TYPE.Dispose();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Terminal Type not Found...!')", true);
                    return;
                }
                StreamReader sr = new StreamReader(Filepath + "\\" + Filename);
                TextATMEJ.Text = sr.ReadToEnd();
                this.ModalPopupEJViewer.Show();
              
                string lin = TextATMEJ.Text;
                StreamWriter files;
                if (File.Exists(@"" + EJViewerPath + "\\" + Microsoft.VisualBasic.Strings.Format(Convert.ToDateTime(ExtractDate).Date, "dd-MMM-yy")))
                {
                    if (File.Exists(@"" + EJViewerPath + "\\" + Microsoft.VisualBasic.Strings.Format(Convert.ToDateTime(ExtractDate).Date, "dd-MMM-yy") + "\\" + Filename))
                    {

                        File.Delete(@"" + EJViewerPath + "\\" + Microsoft.VisualBasic.Strings.Format(Convert.ToDateTime(ExtractDate).Date, "dd-MMM-yy") + "\\" + Filename);
                        files = new StreamWriter(@"" + EJViewerPath + "\\" + Microsoft.VisualBasic.Strings.Format(Convert.ToDateTime(ExtractDate).Date, "dd-MMM-yy") + "\\" + Filename);
                    }
                    else
                    {
                        files = new StreamWriter(@"" + EJViewerPath + "\\" + Microsoft.VisualBasic.Strings.Format(Convert.ToDateTime(ExtractDate).Date, "dd-MMM-yy") + "\\" + Filename);
                    }
                }
                else
                {
                    DirectoryInfo createFolder = new DirectoryInfo(@"" + EJViewerPath + "\\" + Microsoft.VisualBasic.Strings.Format(Convert.ToDateTime(ExtractDate).Date, "dd-MMM-yy"));
                    createFolder.Create();
                    files = new StreamWriter(@"" + EJViewerPath + "\\" + Microsoft.VisualBasic.Strings.Format(Convert.ToDateTime(ExtractDate).Date, "dd-MMM-yy") + "\\" + Filename);
                }                   
                files.WriteLine(lin);
                files.Close();
                file.Close();
                btnSave.Text = "Export EJ";
            }
            catch (Exception ex)
            {
                acv.Write("MR:- Exception " + ex.ToString(), Session["LogFileName"].ToString());
            }

        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string UniqueId = string.Empty;
            for (int i = 0; i < gvChildTxn.Rows.Count; i++)
            {
                GridViewRow grRow = gvChildTxn.Rows[i];
                if (grRow.Cells[1].Text.Replace("&nbsp;", "") == Session["EJ_VIEWER_KEY"].ToString())
                {
                    UniqueId = grRow.Cells[0].Text.Replace("&nbsp;", "");
                    break;
                }
            }

            if (btnSave.Text == "Export PDF")
            {
                //Response.BufferOutput = true;

                //// Set Response.ContentType
                //Response.ContentType = GetContentType(fileExtension);

                //// Append header
                //Response.AppendHeader("Content-Disposition", "attachment; filename=" + fileName);
                Response.BufferOutput = true;

                // Set Response.ContentType
                string fileExtension = ".txt";
                Response.ContentType = GetContentType(fileExtension);

                // Append header
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Session["Filename"]);
                //Read the Data from Input File
                StreamReader rdr = new StreamReader(@"" + EJViewerPath + "\\" + Microsoft.VisualBasic.Strings.Format(Convert.ToDateTime(Session["ExtractDate"]).Date, "dd-MMM-yy") + "\\" + Session["Filename"]);
                //Create a New instance on Document Class
                Document doc = new Document();
                //Create a New instance of PDFWriter Class for Output File
                PdfWriter.GetInstance(doc, new FileStream(@"" + EJViewerPath + "\\" + Microsoft.VisualBasic.Strings.Format(Convert.ToDateTime(Session["ExtractDate"]).Date, "dd-MMM-yy") + "\\" + Session["Filename"], FileMode.Create));
                //Open the Document
                doc.Open();
                //Add the content of Text File to PDF File
                doc.Add(new Paragraph(rdr.ReadToEnd()));
                //Close the Document
                doc.Close();
                //Open the Converted PDF File

                //Response.ContentType = "Application/pdf";
                //Response.AppendHeader("Content-Disposition", "attachment; filename=help.pdf");
                //Response.TransmitFile(@"" + EJViewerPath + "EJViewer.pdf");
                //Response.End();
                rdr.Close();
                System.Diagnostics.Process.Start(@"" + EJViewerPath + "\\" + UniqueId + "_View.pdf");
            }
            else
            {


                Stream download = null;
                try
                {
                    Response.BufferOutput = true;
                    string fileExtension = ".txt";
                    Response.ContentType = GetContentType(fileExtension);
                    Response.AppendHeader("Content-Disposition", "attachment; filename=" + Session["Filename"]);
                    StreamReader rdr = new StreamReader(@"" + EJViewerPath + "\\" + Microsoft.VisualBasic.Strings.Format(Convert.ToDateTime(Session["ExtractDate"]).Date, "dd-MMM-yy") + "\\" + Session["Filename"]);
                    Document doc = new Document();
                    PdfWriter.GetInstance(doc, new FileStream(@"" + EJViewerPath + "\\" + Microsoft.VisualBasic.Strings.Format(Convert.ToDateTime(Session["ExtractDate"]).Date, "dd-MMM-yy") + "\\" + Session["Filename"] + ".pdf", FileMode.Create));
                    doc.Open();
                    doc.Add(new Paragraph(rdr.ReadToEnd()));
                    doc.Close();
                    rdr.Close();
                    const int bufferLength = 10000;
                    byte[] buffer = new Byte[bufferLength];
                    int length = 0;
                    FileStream fileStream = new FileStream(@"" + EJViewerPath + "\\" + Microsoft.VisualBasic.Strings.Format(Convert.ToDateTime(Session["ExtractDate"]).Date, "dd-MMM-yy") + "\\" + Session["Filename"], FileMode.Open, FileAccess.Read);
                    download = fileStream;
                    do
                    {
                        if (Response.IsClientConnected)
                        {
                            length = download.Read(buffer, 0, bufferLength);
                            Response.OutputStream.Write(buffer, 0, length);
                            buffer = new Byte[bufferLength];
                        }
                        else
                        {
                            length = -1;
                        }
                    }
                    while (length > 0);

                    Response.Flush();
                    Response.End();
                    // System.Diagnostics.Process.Start(@"" + EJViewerPath + "\\" + Microsoft.VisualBasic.Strings.Format(Convert.ToDateTime(Session["ExtractDate"]).Date, "dd-MMM-yy") + "\\" + Session["Filename"] + ".pdf");
                }
                finally
                {
                    if (download != null)
                    {
                        download.Close();
                    }
                    else
                    {

                    }
                }

            }
        }
        private string GetContentType(string fileExtension)
        {
            if (string.IsNullOrEmpty(fileExtension))
                return string.Empty;

            string contentType = string.Empty;
            switch (fileExtension)
            {
                case ".htm":
                case ".html":
                    contentType = "text/HTML";
                    break;

                case ".txt":
                    contentType = "text/plain";
                    break;

                case ".doc":
                case ".rtf":
                case ".docx":
                    contentType = "Application/msword";
                    break;

                case ".xls":
                case ".xlsx":
                    contentType = "Application/x-msexcel";
                    break;

                case ".jpg":
                case ".jpeg":
                    contentType = "image/jpeg";
                    break;

                case ".gif":
                    contentType = "image/GIF";
                    break;

                case ".pdf":
                    contentType = "application/pdf";
                    break;
            }

            return contentType;
        }
        //Ej Viewer
        protected void btnEJViewer_Click(object sender, EventArgs e)
        {
            EJVIWERA();
        }
        public void EJVIWERA()
        {
            objManRec.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), PageName, "Manual Reconciliation EJ Viewer Page Loading");
            string UniqueId = string.Empty;
            string Terminal_id = string.Empty;
            for (int i = 0; i < gvChildTxn.Rows.Count; i++)
            {
                GridViewRow grRow = gvChildTxn.Rows[i];
                if (grRow.Cells[1].Text.Replace("&nbsp;", "") == Session["EJ_VIEWER_KEY"].ToString())
                {
                    UniqueId = grRow.Cells[0].Text.Replace("&nbsp;", "");
                    Terminal_id = grRow.Cells[4].Text.Replace("&nbsp;", "");
                    break;
                }
            }
            if (UniqueId == "") ShowMsg("EJ Record not found");
            else
            {
                TextATMEJ.Text = objManRec.GetEJDetails(UniqueId);
                if (TextATMEJ.Text == "")
                {
                    TextATMEJ.Text = objManRec.GetEJDet_Matched(UniqueId, Terminal_id);
                }
                if (TextATMEJ.Text == "")
                {
                    TextATMEJ.Text = objManRec.GetEJDet_Pending(UniqueId, Terminal_id);
                }
                // Compose a string that consists of three lines.
                string lines = TextATMEJ.Text;


                // Write the string to a file.
                StreamWriter file = new StreamWriter(@"" + EJViewerPath + "\\" + UniqueId + "_View.txt");
                file.WriteLine(lines);

                file.Close();
                btnSave.Text = "Export PDF";
                ModalPopupEJViewer.Show();
            }
            objManRec.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), PageName, "Manual Reconciliation EJ Viewer Page Loaded Successfully");

        }
        //Manual Reconciliation
        protected void btnDeauthTxn_Click(object sender, EventArgs e)
        {
            //Deauth for manual reconcilation
            Manipulate("MRR");


        }
        protected void btnMatchTxn_Click(object sender, EventArgs e)
        {
            objManRec.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), PageName, "Manual Reconciliation Button Clicked");
            Manipulate("MR");
            objManRec.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), PageName, "Manual Reconciliation done Successfully");
        }
        //Upload Document
        protected void btnUploadEjLog_Click(object sender, ImageClickEventArgs e)
        {

        }
        protected void btnUploadCashTally_Click(object sender, ImageClickEventArgs e)
        {

        }
        protected void btnUploadFCR_Click(object sender, ImageClickEventArgs e)
        {

        }        
        protected void btnrject_Click(object sender, EventArgs e)
        {
            Manipulate("REJ");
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
                string NetworkName = string.Empty;
                string TxnIdentifier = string.Empty;
                string Device = string.Empty;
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
                                        objManRec.ManipulateTransaction(Type, SeqNo, Pan, RefNum, TxnDate, TraceNo,string.Empty, TerminalID, ((ddlRemarks.SelectedItem.Text == "OTHERS") ? txtRemarks.Text.Trim() : ddlRemarks.SelectedItem.Text),string.Empty,string.Empty,string.Empty, out Msg);
                                        if (Msg != string.Empty)
                                            AlertMsg = AlertMsg + Msg;
                                    }
                                }
                                if (AlertMsg != "")
                                    ShowMsg(AlertMsg);
                            }
                        }
                        break;
                    //Reject Complaints
                    case "RC":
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
                                        TraceNo = GvRow.Cells[14].Text.Replace("&nbsp;", "");
                                        objManRec.ManipulateTransaction(Type, SeqNo, Pan, RefNum, TxnDate, TraceNo, string.Empty, TxnUnqId, ((ddlRemarks.SelectedItem.Text == "OTHERS") ? txtRemarks.Text.Trim() : ddlRemarks.SelectedItem.Text), string.Empty, string.Empty, string.Empty, out Msg);
                                        if (Msg != string.Empty)
                                            AlertMsg = AlertMsg + Msg;
                                    }
                                }
                                if (AlertMsg != "")
                                    ShowMsg(AlertMsg);
                            }
                        }
                        break;
                    #endregion
                    #region PreArbitration
                    //Accept PreArbitration
                    case "AP":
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
                                        TraceNo = GvRow.Cells[14].Text.Replace("&nbsp;", "");
                                        objManRec.ManipulateTransaction(Type, SeqNo, Pan, RefNum, TxnDate, TraceNo, string.Empty, TxnUnqId, ((ddlRemarks.SelectedItem.Text == "OTHERS") ? txtRemarks.Text.Trim() : ddlRemarks.SelectedItem.Text), string.Empty, string.Empty, string.Empty, out Msg);
                                        if (Msg != string.Empty)
                                            AlertMsg = AlertMsg + Msg;
                                    }
                                }
                                if (AlertMsg != "")
                                    ShowMsg(AlertMsg);
                            }
                        }
                        break;

                    //Reject PreArbitration
                    case "RP":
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
                                        TraceNo = GvRow.Cells[14].Text.Replace("&nbsp;", "");
                                        objManRec.ManipulateTransaction(Type, SeqNo, Pan, RefNum, TxnDate, TraceNo, string.Empty, TxnUnqId, ((ddlRemarks.SelectedItem.Text == "OTHERS") ? txtRemarks.Text.Trim() : ddlRemarks.SelectedItem.Text), string.Empty, string.Empty, string.Empty, out Msg);
                                        if (Msg != string.Empty)
                                            AlertMsg = AlertMsg + Msg;
                                    }
                                }
                                if (AlertMsg != "")
                                    ShowMsg(AlertMsg);
                            }
                        }
                        break;
                    #endregion
                    #region GoodFaith
                    //Accept GoodFaith
                    case "AG":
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
                                        TraceNo = GvRow.Cells[14].Text.Replace("&nbsp;", "");
                                        objManRec.ManipulateTransaction(Type, SeqNo, Pan, RefNum, TxnDate, TraceNo, string.Empty, TxnUnqId, ((ddlRemarks.SelectedItem.Text == "OTHERS") ? txtRemarks.Text.Trim() : ddlRemarks.SelectedItem.Text), string.Empty, string.Empty, string.Empty, out Msg);
                                        if (Msg != string.Empty)
                                            AlertMsg = AlertMsg + Msg;
                                    }
                                }
                                if (AlertMsg != "")
                                    ShowMsg(AlertMsg);
                            }
                        }
                        break;
                    //Reject GoodFaith
                    case "RG":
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
                                        TraceNo = GvRow.Cells[14].Text.Replace("&nbsp;", "");
                                        objManRec.ManipulateTransaction(Type, SeqNo, Pan, RefNum, TxnDate, TraceNo, string.Empty, TxnUnqId, ((ddlRemarks.SelectedItem.Text == "OTHERS") ? txtRemarks.Text.Trim() : ddlRemarks.SelectedItem.Text), string.Empty, string.Empty, string.Empty, out Msg);
                                        if (Msg != string.Empty)
                                            AlertMsg = AlertMsg + Msg;
                                    }
                                }
                                if (AlertMsg != "")
                                    ShowMsg(AlertMsg);
                            }
                        }
                        break;
                    #endregion
                    #region ChargeBack
                    //Accept ChargeBack
                    case "ACB":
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
                                        TraceNo = GvRow.Cells[14].Text.Replace("&nbsp;", "");
                                        objManRec.ManipulateTransaction(Type, SeqNo, Pan, RefNum, TxnDate, TraceNo, string.Empty, TxnUnqId, ((ddlRemarks.SelectedItem.Text == "OTHERS") ? txtRemarks.Text.Trim() : ddlRemarks.SelectedItem.Text), string.Empty, string.Empty, string.Empty, out Msg);
                                        if (Msg != string.Empty)
                                            AlertMsg = AlertMsg + Msg;
                                    }
                                }
                                if (AlertMsg != "")
                                    ShowMsg(AlertMsg);
                            }
                        }
                        break;
                    //Reject ChargeBack
                    case "RCB":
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
                                        TraceNo = GvRow.Cells[14].Text.Replace("&nbsp;", "");
                                        objManRec.ManipulateTransaction(Type, SeqNo, Pan, RefNum, TxnDate, TraceNo, string.Empty, TxnUnqId, ((ddlRemarks.SelectedItem.Text == "OTHERS") ? txtRemarks.Text.Trim() : ddlRemarks.SelectedItem.Text), string.Empty, string.Empty, string.Empty, out Msg);
                                        if (Msg != string.Empty)
                                            AlertMsg = AlertMsg + Msg;
                                    }
                                }
                                if (AlertMsg != "")
                                    ShowMsg(AlertMsg);
                            }
                        }
                        break;
                    #endregion
                    #region ManualReconciliation
                    //ManualReconciliation
                    case "MR":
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
                                        TraceNo = GvRow.Cells[14].Text.Replace("&nbsp;", "");
                                        TerminalID = GvRow.Cells[10].Text.Replace("&nbsp;", "");
                                        NetworkName = GvRow.Cells[8].Text.Replace("&nbsp;", "");
                                        TxnIdentifier = GvRow.Cells[16].Text.Replace("&nbsp;", "");
                                        Device = GvRow.Cells[17].Text.Replace("&nbsp;", "");

                                        objManRec.ManipulateTransaction(Type, SeqNo, Pan, RefNum, TxnDate, TraceNo, Device, TerminalID, ((ddlRemarks.SelectedItem.Text == "OTHERS") ? txtRemarks.Text.Trim() : ddlRemarks.SelectedItem.Text), NetworkName, ddlTxnSearchFrm.SelectedItem.Value, TxnIdentifier, out Msg);
                                        if (Msg != string.Empty)
                                            AlertMsg = AlertMsg + Msg;
                                    }
                                }
                                if (AlertMsg != "")
                                    ShowMsg(AlertMsg);
                            }
                        }
                        break;
                    case "REJ":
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
                                        TraceNo = GvRow.Cells[14].Text.Replace("&nbsp;", "");
                                        TerminalID = GvRow.Cells[10].Text.Replace("&nbsp;", "");
                                        NetworkName = GvRow.Cells[8].Text.Replace("&nbsp;", "");
                                        TxnIdentifier = GvRow.Cells[16].Text.Replace("&nbsp;", "");
                                        Device = GvRow.Cells[17].Text.Replace("&nbsp;", "");

                                        objManRec.ManipulateTransaction(Type, SeqNo, Pan, RefNum, TxnDate, TraceNo, Device, TerminalID, ((ddlRemarks.SelectedItem.Text == "OTHERS") ? txtRemarks.Text.Trim() : ddlRemarks.SelectedItem.Text), NetworkName, ddlTxnSearchFrm.SelectedItem.Value, TxnIdentifier, out Msg);
                                        if (Msg != string.Empty)
                                            AlertMsg = AlertMsg + Msg;
                                    }
                                }
                                if (AlertMsg != "")
                                    ShowMsg(AlertMsg);
                            }
                        }
                        break;
                    //case "M":
                    //    {
                    //        if (RootGridValidation())
                    //        {
                    //            string Msg = string.Empty;
                    //            foreach (GridViewRow GvRow in gvTxn.Rows)
                    //            {
                    //                if (((CheckBox)GvRow.FindControl("chkSelect")).Checked)
                    //                {
                    //                    SeqNo = GvRow.Cells[5].Text.Replace("&nbsp;", "");
                    //                    Pan = GvRow.Cells[2].Text.Replace("&nbsp;", "");
                    //                    TxnDate = GvRow.Cells[3].Text.Replace("&nbsp;", "");
                    //                    RefNum = GvRow.Cells[4].Text.Replace("&nbsp;", "");
                    //                    TraceNo = GvRow.Cells[14].Text.Replace("&nbsp;", "");
                    //                    TxnUnqId = GvRow.Cells[16].Text.Replace("&nbsp;", "");
                    //                    objManRec.ManipulateTransaction(Type, SeqNo, Pan, RefNum, TxnDate, TraceNo, TxnUnqId, ((ddlRemarks.SelectedItem.Text == "OTHERS") ? txtRemarks.Text.Trim() : ddlRemarks.SelectedItem.Text), out Msg);
                    //                    if (Msg != string.Empty)
                    //                        AlertMsg = AlertMsg + Msg;
                    //                }
                    //            }
                    //            if (AlertMsg != "")
                    //                ShowMsg(AlertMsg);
                    //        }
                    //    }
                    //    break;
                    //case "C":
                    //    {
                    //        if (RootGridValidation())
                    //        {
                    //            string Msg = string.Empty;
                    //            foreach (GridViewRow GvRow in gvTxn.Rows)
                    //            {
                    //                if (((CheckBox)GvRow.FindControl("chkSelect")).Checked)
                    //                {
                    //                    SeqNo = GvRow.Cells[5].Text.Replace("&nbsp;", "");
                    //                    Pan = GvRow.Cells[2].Text.Replace("&nbsp;", "");
                    //                    TxnDate = GvRow.Cells[3].Text.Replace("&nbsp;", "");
                    //                    RefNum = GvRow.Cells[4].Text.Replace("&nbsp;", "");
                    //                    TraceNo = GvRow.Cells[14].Text.Replace("&nbsp;", "");
                    //                    TxnUnqId = GvRow.Cells[16].Text.Replace("&nbsp;", "");
                    //                    objManRec.ManipulateTransaction(Type, SeqNo, Pan, RefNum, TxnDate, TraceNo, TxnUnqId, ((ddlRemarks.SelectedItem.Text == "OTHERS") ? txtRemarks.Text.Trim() : ddlRemarks.SelectedItem.Text), out Msg);
                    //                    if (Msg != string.Empty)
                    //                        AlertMsg = AlertMsg + Msg;
                    //                }
                    //            }
                    //            if (AlertMsg != "")
                    //                ShowMsg(AlertMsg);
                    //        }
                    //    }
                    //    break;
                    case "MRR":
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
                                        TraceNo = GvRow.Cells[14].Text.Replace("&nbsp;", "");
                                        TxnUnqId = GvRow.Cells[16].Text.Replace("&nbsp;", "");
                                        objManRec.ManipulateTransaction(Type, SeqNo, Pan, RefNum, TxnDate, TraceNo, string.Empty, TxnUnqId, ((ddlRemarks.SelectedItem.Text == "OTHERS") ? txtRemarks.Text.Trim() : ddlRemarks.SelectedItem.Text), string.Empty, string.Empty, string.Empty, out Msg);
                                        if (Msg != string.Empty)
                                            AlertMsg = AlertMsg + Msg;
                                    }
                                }
                                if (AlertMsg != "")
                                    ShowMsg(AlertMsg);
                            }
                        }
                        break;

                    #endregion
                    #region RaiseChargeback
                    case "ICHBK":
                        {
                            RaiseDispute("ICHBK");
                        }
                        break;
                    #endregion RaiseChargeback
                    #region Pro-Active CRADJ
                    case "CRADJ":
                        {
                            RaiseDispute("CRADJ");
                        }
                        break;
                    #endregion Pro-Active CRADJ
                    #region Pro-Active DRADJ
                    case "DRADJ":
                        {
                            RaiseDispute("DRADJ");
                        }
                        break;
                    #endregion Pro-Active DRADJ
                }
                Filter(1);
            }
            catch (Exception Ex) { ShowMsg(Ex.Message); }
        }
        private void RaiseDispute(string DisputeType)
        {
            if (RootGridValidation())
            {
                string Msg = string.Empty;
                DataTable dtChbk = new DataTable();
                dtChbk.Columns.Add("CHN");
                dtChbk.Columns.Add("RefNo");
                dtChbk.Columns.Add("AccNo");
                dtChbk.Columns.Add("NetworkName");
                dtChbk.Columns.Add("TxnDate");
                dtChbk.Columns.Add("DisputeRegDate");
                dtChbk.Columns.Add("DueDate");
                dtChbk.Columns.Add("CustomerName");
                dtChbk.Columns.Add("TerminalId");
                dtChbk.Columns.Add("BranchName");
                dtChbk.Columns.Add("BankName");
                dtChbk.Columns.Add("SwResCode");
                dtChbk.Columns.Add("MemResCode");
                dtChbk.Columns.Add("AmtTxn");
                dtChbk.Columns.Add("AmtDispensed");
                dtChbk.Columns.Add("AmtClaimed");
                dtChbk.Columns.Add("Desc");
                dtChbk.Columns.Add("ChbkType");
                foreach (GridViewRow GvRow in gvTxn.Rows)
                {
                    if (((CheckBox)GvRow.FindControl("chkSelect")).Checked)
                    {
                        DataRow dr = dtChbk.NewRow();
                        dr["CHN"] = GvRow.Cells[2].Text.Replace("&nbsp;", "");
                        dr["RefNo"] = GvRow.Cells[4].Text.Replace("&nbsp;", "");
                        dr["AccNo"] = GvRow.Cells[15].Text.Replace("&nbsp;", "");
                        dr["NetworkName"] = GvRow.Cells[8].Text.Replace("&nbsp;", "");
                        dr["TxnDate"] = objManRec.FormatDate("yyyy-MM-dd", GvRow.Cells[3].Text.Replace("&nbsp;", ""), "dd-MMM-yy");
                        dr["DisputeRegDate"] = "";
                        dr["DueDate"] = "";
                        dr["CustomerName"] = "";
                        dr["TerminalId"] = GvRow.Cells[10].Text.Replace("&nbsp;", "");
                        dr["BranchName"] = "";
                        dr["BankName"] = "";
                        dr["SwResCode"] = "";
                        dr["MemResCode"] = "";
                        dr["AmtTxn"] = GvRow.Cells[6].Text.Replace("&nbsp;", "");
                        dr["AmtDispensed"] = "";
                        dr["AmtClaimed"] = "";
                        dr["Desc"] = "";
                        dr["ChbkType"] = DisputeType;
                        dtChbk.Rows.Add(dr);

                    }
                }
                gvChargeBack.DataSource = dtChbk;
                gvChargeBack.DataBind();
                this.ModalPopUpExtender.Show();
            }
        }
        protected void gvChargeBack_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DropDownList ddl = (DropDownList)e.Row.FindControl("ddlNetworkName");
                objManRec.BindNetwork(ddl, Session["FinId"].ToString(), PageName);

            }
        }
        private void BulkRaiseDispute()
        {
            this.ModalPopUpExtender.Show();
            foreach (GridViewRow dr in gvChargeBack.Rows)
            {
                Label lblChargebackId = (Label)dr.FindControl("lblChargebackId");
                if (lblChargebackId.Text == "Not Generated")
                {
                    TextBox txtChargebackType = (TextBox)dr.FindControl("txtChargebackType");
                    TextBox txtCHN = (TextBox)dr.FindControl("txtCHN");
                    TextBox txtRefNo = (TextBox)dr.FindControl("txtRefNo");
                    DropDownList ddlNetworkName = (DropDownList)dr.FindControl("ddlNetworkName");
                    TextBox txtTxnDate = (TextBox)dr.FindControl("txtTxnDate");
                    TextBox txtDisputeRegDate = (TextBox)dr.FindControl("txtDisputeRegDate");
                    TextBox txtDueDate = (TextBox)dr.FindControl("txtDueDate");
                    TextBox txtTerminalId = (TextBox)dr.FindControl("txtTerminalId");
                    TextBox txtBranchName = (TextBox)dr.FindControl("txtBranchName");
                    TextBox txtBankName = (TextBox)dr.FindControl("txtBankName");
                    TextBox txtAmountofTxn = (TextBox)dr.FindControl("txtAmtTxn");
                    TextBox txtAmtDispensed = (TextBox)dr.FindControl("txtAmtDispensed");
                    TextBox txtAmtClaimed = (TextBox)dr.FindControl("txtAmtClaimed");
                    TextBox txtDesc = (TextBox)dr.FindControl("txtDesc");
                    TextBox txtAccNo = (TextBox)dr.FindControl("txtAccNo");
                    TextBox txtCustomerName = (TextBox)dr.FindControl("txtCustomerName");
                    TextBox txtSwResCode = (TextBox)dr.FindControl("txtSwResCode");
                    TextBox txtMemResCode = (TextBox)dr.FindControl("txtMemResCode");
                    if (txtCHN.Text.Trim() == "" || txtRefNo.Text.Trim() == "" || ddlNetworkName.SelectedIndex == 0 || txtTxnDate.Text.Trim() == "" || txtDisputeRegDate.Text.Trim() == "" || txtDueDate.Text.Trim() == "" || txtTerminalId.Text.Trim() == "" || txtBranchName.Text.Trim() == "" || txtBankName.Text.Trim() == "" || txtAmountofTxn.Text.Trim() == "" || txtAmtDispensed.Text.Trim() == "" || txtAmtClaimed.Text.Trim() == "" || txtDesc.Text.Trim() == "")
                    {
                        ShowMsg("Please fill neccessary fields");
                        return;
                    }
                    objDispute.ChargebackType = txtChargebackType.Text.Trim();
                    objDispute.TerminalID = txtTerminalId.Text.Trim();
                    objDispute.Pan = txtCHN.Text.Trim();
                    objDispute.BranchName = txtBranchName.Text.Trim();
                    objDispute.RefNumber = txtRefNo.Text.Trim();
                    objDispute.BankName = txtBankName.Text.Trim();
                    objDispute.AccountNumber = txtAccNo.Text.Trim();
                    objDispute.SwitchRspCode = txtSwResCode.Text.Trim();
                    objDispute.NameofCustomer = txtCustomerName.Text.Trim().ToUpper();
                    objDispute.MemberRspCode = txtMemResCode.Text.Trim();
                    objDispute.Network = ddlNetworkName.SelectedItem.Text.Trim();
                    objDispute.AmountofTxn = txtAmountofTxn.Text.Trim();
                    objDispute.TransactionDate = txtTxnDate.Text.Trim();
                    objDispute.AmountDispensed = txtAmtDispensed.Text.Trim();
                    objDispute.Date_Of_Claim = txtDisputeRegDate.Text.Trim();
                    objDispute.AmountClaimed = txtAmtClaimed.Text.Trim();
                    objDispute.DueDate = txtDueDate.Text.Trim();
                    objDispute.Description = txtDesc.Text.Trim();
                    objDispute.ManipulateDispute();
                    lblChargebackId.Text = objDispute.ErrorMsg;

                }
            }

        }
        private void BulkRaiseProActiveComplaint(string Type)
        {
            foreach (GridViewRow GvRow in gvTxn.Rows)
            {
                if (((CheckBox)GvRow.FindControl("chkSelect")).Checked)
                {
                    objComplaint.Complaint_Type = Type;
                    objComplaint.Date_Of_Claim = "";
                    objComplaint.Bank = Session["FinName"].ToString();
                    objComplaint.Network = GvRow.Cells[8].Text.Replace("&nbsp;", "");
                    objComplaint.CHN = GvRow.Cells[2].Text.Replace("&nbsp;", "");
                    objComplaint.Ac_No = GvRow.Cells[15].Text.Replace("&nbsp;", "");
                    objComplaint.Txn_Amount = GvRow.Cells[6].Text.Replace("&nbsp;", "");
                    objComplaint.Disp_Amt = GvRow.Cells[6].Text.Replace("&nbsp;", "");
                    objComplaint.Claim_Amt = GvRow.Cells[6].Text.Replace("&nbsp;", "");
                    objComplaint.RefNum = GvRow.Cells[4].Text.Replace("&nbsp;", "");
                    objComplaint.Txn_Date = objManRec.FormatDate("yyyy-MM-dd", GvRow.Cells[3].Text.Replace("&nbsp;", ""), "dd-MMM-yy");
                    objComplaint.Narration = ((ddlRemarks.SelectedItem.Text == "OTHERS") ? txtRemarks.Text.Trim() : ddlRemarks.SelectedItem.Text);
                    objComplaint.Term_ID = GvRow.Cells[10].Text.Replace("&nbsp;", "");
                    objComplaint.ManipulateComplaint();
                }
            }
        }
    }
}