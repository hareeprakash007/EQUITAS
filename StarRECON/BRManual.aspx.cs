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
using iTextSharp.text.html.simpleparser;
using ClosedXML.Excel;
using StarRecon;
//using System.Windows.Forms;

namespace StarRECON
{
    public partial class BRManual : System.Web.UI.Page
    {
        BL_BR_Manual_Reconcile objManRec = new BL_BR_Manual_Reconcile();
        BL_DisputeManagement objDispute = new BL_DisputeManagement();
        BL_ComplaintRegister objComplaint = new BL_ComplaintRegister();
        ActivityLog acv = new ActivityLog();
        string EJViewerPath = HttpContext.Current.Server.MapPath(@"Files\EJViewer\");
        string PageName = "Manual Reconciliation";
        string statement_unique_id = string.Empty;
        string ledger_unique_id = string.Empty;
        string SeqNo = string.Empty, Pan = string.Empty, RefNum = string.Empty, TxnDate = string.Empty, TraceNo = string.Empty, TxnUnqId = string.Empty, AlertMsg = string.Empty;
        string LERGER_UNIQUE_ID, LERGER_DATE, LERGER_AMOUNT, LERGER_CURRENCY, LERGER_ACC_NO, LERGER_DR_CR, LERGER_OWN_REF, LERGER_TXN_REF, SWIFT_UNIQUE_ID, SWIFT_DATE, SWIFT_AMOUNT, SWIFT_CURRENCY, SWIFT_ACC_NO, SWIFT_DR_CR, SWIFT_OWN_REF, SWIFT_TXN_REF, LERGER_SEQ_NUM, SWIFT_SEQ_NUM, Diff_amount, STMTSEQ, ENSEQ, STMTENTITY, ENENTITY;
        string TerminalID = string.Empty;
        string STMTENTITY_VAR;
        string STMTSEQ_VAR;
        string ECENTITY_VAR;
        string ENSEQ_VAR;
        int STMTTXTCOUNT = 0;
        int RecCnt = 0;
        GridViewRow row = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal);
        string Entity;
        string searchfrom;

        public string totalEncolectCount = "0";
        public string totalLedgerCount = "0";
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
                objManRec.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), PageName, "Manual Reconciliation Page Loaded");
                objManRec.SetTxnViewerKeyToSession(Session["FinId"].ToString());
                HtmlGenericControl DivContent = (HtmlGenericControl)Master.FindControl("DivMasterContent");
                DivContent.Style.Add("height", "680px");
                objManRec.BindChildBank(ddlBankType, Session["FinId"].ToString(), PageName, false);
                UserMode.Value = Session["Mode"].ToString();
              //  ddlbankname.Enabled = false;
                // objManRec.BindDevicetype(ddlDeviceType, Session["FinId"].ToString(), PageName); 
                //DataTable dt = new DataTable();
                //dt.Columns.AddRange(new DataColumn[3] { new DataColumn("Id", typeof(int)),
                //        new DataColumn("Name", typeof(string)),
                //        new DataColumn("Country",typeof(string)) });
                //dt.Rows.Add(1, "John Hammond", "United States");
                //dt.Rows.Add(2, "Mudassar Khan", "India");
                //dt.Rows.Add(3, "Suzanne Mathews", "France");
                //dt.Rows.Add(4, "Robert Schidner", "Russia");
                //GridView2.DataSource = dt;
                //GridView2.DataBind();
                ////GridView2.DataSource = dt;
                ////GridView2.DataBind();
                //objManRec.BindTxnRootGrid1(GridView2, Session["FinId"].ToString());
                //DataTable dt1 = new DataTable();
                //dt1.Columns.AddRange(new DataColumn[3] { new DataColumn("TXN_UNIQUE_ID", typeof(int)),
                //        new DataColumn("TXN_DATE", typeof(string)),
                //        new DataColumn("SET_DATE", typeof(string))});
                //GridView2.DataSource = dt1;
                //GridView2.DataBind();
                //div2.Visible = false;
                //div6.Visible = false;
                //ddlTxnNature.SelectedItem.Text = "Please Select";
                //objManRec.BindManualTxnType(ddlTransactionType);
                //  objManRec.BindNetworkNAME(ddlNetworkName, Session["FinId"].ToString(), PageName);
                //objManRec.BindNostroTransactionType(ddlnostroTransactionType, Session["FinId"].ToString(), PageName);
                //objManRec.BindACCNO(ddlaccno, Session["FinId"].ToString(), PageName);
                //objManRec.BindFilterNos(gvFilterNos);
                //objManRec.BindEntityNetwork(ddlTxnSearchFrm, Session["FinId"].ToString(), PageName);
                //gvTxnPresentAbsent.DataSource = objManRec.BindEntityMergedNetworkName(Session["FinId"].ToString(), PageName);
                //gvTxnPresentAbsent.DataBind();
                //objManRec.BindReasonCode(ddlRemarks, Session["FinId"].ToString(), PageName);
                //ddlRemarks.Items.RemoveAt(0);
                //ddlRemarks.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select Remarks--", "0"));
                //ddlRemarks.Items.Add("OTHERS");
                //Filter(1);
            }
            else
            {
                if (!string.IsNullOrEmpty(hdnStmtAmount.Value))
                    lblstmtamt.Text = hdnStmtAmount.Value;
                if (!string.IsNullOrEmpty(hdnLedgerAmount.Value))
                    lblledgeramt.Text = hdnLedgerAmount.Value;
                if (!string.IsNullOrEmpty(hdnStmtCount.Value))
                    lblcount.Text = hdnStmtCount.Value;
                if (!string.IsNullOrEmpty(hdnLegerCount.Value))
                    Label1.Text = hdnLegerCount.Value;
                if (!string.IsNullOrEmpty(hdnAmtDiffer.Value))
                    Label3.Text = hdnAmtDiffer.Value;
            }
            //gvTxn.UseAccessibleHeader = true;
            //gvTxn.HeaderRow.TableSection = TableRowSection.TableHeader;   

        }
        //private void PopulatePager(int recordCount, int currentPage)
        //{
        //    double dblPageCount = (double)((decimal)recordCount / decimal.Parse(ddlPageSize.SelectedValue));
        //    int pageCount = (int)Math.Ceiling(dblPageCount);
        //    pageCount = (pageCount > 15 ? 15 : pageCount);
        //    List<System.Web.UI.WebControls.ListItem> pages = new List<System.Web.UI.WebControls.ListItem>();
        //    if (pageCount > 0)
        //    {
        //        pages.Add(new System.Web.UI.WebControls.ListItem("First", "1", currentPage > 1));
        //        for (int i = 1; i <= pageCount; i++)
        //        {
        //            pages.Add(new System.Web.UI.WebControls.ListItem(i.ToString(), i.ToString(), i != currentPage));
        //        }
        //        pages.Add(new System.Web.UI.WebControls.ListItem("Last", pageCount.ToString(), currentPage < pageCount));
        //    }
        //    rptPager.DataSource = pages;
        //    rptPager.DataBind();
        //}
        //protected void ddlTxnSearchFrm_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (ddlTxnSearchFrm.SelectedItem.Text != "--Select--")
        //    {
        //        ddltranstype.Visible = false;
        //        lblsearchd.Visible = false;
        //    }
        //    else
        //    {
        //        ddltranstype.Visible = true;
        //        lblsearchd.Visible = true;
        //    }
        //}
        protected void PageSize_Changed(object sender, EventArgs e)
        {
            //Filter(1);
        }
        protected void Page_Changed(object sender, EventArgs e)
        {
            //int pageIndex = 0;
            //pageIndex = int.Parse((sender as LinkButton).CommandArgument);
            // gvTxn.PageIndex = int.Parse((sender as LinkButton).CommandArgument);
            //Filter(pageIndex);
            //gvTxn.PageIndex = int.Parse((sender as LinkButton).CommandArgument);
            // Filter(1);

        }
        protected void gvTxn_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            //gvTxn.PageIndex = e.NewPageIndex;
            //Filter(1);
        }



        protected void gvTxnOnDataBound(object sender, EventArgs e)
        {
            if (this.gvTxn.Rows.Count == 0)
            {

                totalEncolectCount = "" + 0;
            }

        }

        protected void GridView1OnDataBound(object sender, EventArgs e)
        {
            if (this.GridView1.Rows.Count == 0)
            {
                totalLedgerCount = "" + 0;
            }
            if (this.GridView1.Rows.Count > 0)
            {
                GridView1.UseAccessibleHeader = true;
                GridView1.HeaderRow.TableSection = TableRowSection.TableHeader;

                // GridView1.FooterRow.TableSection = TableRowSection.TableFooter;  
            }
        }

        //public void gvtxndatabound()
        //{

        //    GridViewRow row1 = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal);
        //    for (int i = 0; i < gvTxn.Columns.Count; i++)
        //    {
        //        TableHeaderCell cell1 = new TableHeaderCell();
        //        TextBox txtSearch = new TextBox();
        //        txtSearch.Attributes["placeholder"] = gvTxn.Columns[i].HeaderText;
        //        //  txtSearch.Attributes["placeholder"] = gvTxn;
        //        txtSearch.CssClass = "search_textbox";
        //        txtSearch.ID = "txtsrch";
        //        cell1.Controls.Add(txtSearch);

        //        row1.Controls.Add(cell1);
        //        row1.Cells[0].Text = "Check";

        //    }


        //    gvTxn.HeaderRow.Parent.Controls.AddAt(1, row1);


        //}
        //public void gvtxndatabound1()
        //{

        //    GridViewRow row1 = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal);
        //    for (int i = 0; i < gvTxn.Columns.Count; i++)
        //    {
        //        TableHeaderCell cell1 = new TableHeaderCell();
        //        TextBox txtSearch = new TextBox();
        //        txtSearch.Attributes["placeholder"] = gvTxn.Columns[i].HeaderText;
        //        //  txtSearch.Attributes["placeholder"] = gvTxn;
        //        txtSearch.CssClass = "search_textbox";
        //        txtSearch.ID = "txtsrch";
        //        //cell1.Controls.Add(txtSearch);
        //        if (gvTxn.Rows[0].Cells[4].Text == "")
        //        {
        //            gvTxn.Rows[0].Cells[0].Text = "Check";
        //            gvTxn.Rows[0].Cells[gvTxn.Columns.Count - 1].Text = "";
        //            gvTxn.Rows[0].Cells[i].Controls.Add(txtSearch);

        //            gvTxn.Rows[0].CssClass = "td dupHead";
        //            cell1.Dispose();

        //        }
        //        else
        //        {

        //        }


        //        //gvTxn.Rows[0].Cells[i].Controls.Add(txtSearch);


        //    }

        //}



        //public void gridview1databound()
        //{
        //    GridViewRow row = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal);
        //    for (int i = 0; i < GridView1.Columns.Count; i++)
        //    {

        //        TableHeaderCell cell = new TableHeaderCell();
        //        TextBox txtSearch1 = new TextBox();
        //        txtSearch1.Attributes["placeholder"] = GridView1.Columns[i].HeaderText;
        //        //  txtSearch.Attributes["placeholder"] = gvTxn;
        //        txtSearch1.CssClass = "search_textbox1";
        //        cell.Controls.Add(txtSearch1);
        //        row.Controls.Add(cell);


        //        row.Cells[0].Text = "Check";

        //    }

        //    GridView1.HeaderRow.Parent.Controls.AddAt(1, row);

        //}

        //public void gridview1databound1()
        //{
        //    GridViewRow row = new GridViewRow(0, 0, DataControlRowType.DataRow, DataControlRowState.Normal);
        //    for (int i = 0; i < GridView1.Columns.Count; i++)
        //    {

        //        TableHeaderCell cell = new TableHeaderCell();
        //        TextBox txtSearch1 = new TextBox();
        //        txtSearch1.Attributes["placeholder"] = GridView1.Columns[i].HeaderText;
        //        //  txtSearch.Attributes["placeholder"] = gvTxn;
        //        txtSearch1.CssClass = "search_textbox1";
        //        //cell.Controls.Add(txtSearch1);
        //        GridView1.Rows[0].Cells[GridView1.Columns.Count - 1].Text = "";
        //        GridView1.Rows[0].Cells[0].Text = "Check";
        //        GridView1.Rows[0].CssClass = "td dupHead";
        //        GridView1.Rows[0].Cells[i].Controls.Add(txtSearch1);
        //    }




        //}

        //public void gvtxndatabound2(bool reload)
        //{


        //    if (reload)
        //    {
        //        DataTable _datatable = new DataTable();
        //        for (int i = 0; i < gvTxn.Columns.Count; i++)
        //        {
        //            Type v = gvTxn.Columns[i].GetType();
        //            if (v == typeof(BoundField))
        //            {
        //                _datatable.Columns.Add(((BoundField)gvTxn.Columns[i]).DataField);
        //            }
        //            else
        //            {
        //                _datatable.Columns.Add(gvTxn.Columns[i].ToString());
        //            }

        //        }
        //        foreach (GridViewRow row in gvTxn.Rows)
        //        {
        //            DataRow dr = _datatable.NewRow();
        //            for (int j = 0; j < gvTxn.Columns.Count; j++)
        //            {
        //                if (!row.Cells[j].Text.Equals("&nbsp;"))
        //                {
        //                    Type v = gvTxn.Columns[j].GetType();
        //                    if (v == typeof(BoundField))
        //                    {
        //                        dr[((BoundField)gvTxn.Columns[j]).DataField] = row.Cells[j].Text;
        //                    }
        //                    else
        //                    {
        //                        dr[gvTxn.Columns[j].ToString()] = row.Cells[j].Text;
        //                    }
        //                }

        //            }

        //            _datatable.Rows.Add(dr);
        //        }

        //        //if (gvTxn.Rows.Count>0)
        //        //{
        //        //    DataRow _dr = ((DataRow)_datatable.Rows[0]);
        //        //    int emptyCount = 0;
        //        //    int itemArrayCount = _dr.ItemArray.Length;
        //        //    foreach (var i in _dr.ItemArray) if (string.IsNullOrWhiteSpace(i.ToString())) emptyCount++;

        //        //    if (emptyCount == itemArrayCount) _datatable.Rows.RemoveAt(0);
        //        //}


        //        gvTxn.DataSource = _datatable;
        //        gvTxn.DataBind();
        //    }

        //    //GridViewRow row1 = new GridViewRow(0, 0, DataControlRowType.DataRow, DataControlRowState.Insert);
        //    //for (int i = 0; i < gvTxn.Columns.Count; i++)
        //    //{
        //    //    TableCell cell1 = new TableCell();
        //    //    TextBox txtSearch = new TextBox();
        //    //    txtSearch.Attributes["placeholder"] = gvTxn.Columns[i].HeaderText;
        //    //    //  txtSearch.Attributes["placeholder"] = gvTxn;
        //    //    txtSearch.CssClass = "search_textbox";
        //    //    txtSearch.ID = "txtsrch";
        //    //    cell1.Controls.Add(txtSearch);

        //    //    row1.Controls.Add(cell1);
        //    //    row1.Cells[0].Text = "Check";
        //    //}
        //    //gvTxn.HeaderRow.Parent.Controls.AddAt(1, row1);

        //    if (gvTxn.Rows.Count > 0)
        //    {
        //        for (int i = 0; i < gvTxn.Columns.Count; i++)
        //        {
        //            //TableCell cell1 = new TableCell();
        //            TextBox txtSearch = new TextBox();
        //            txtSearch.Attributes["placeholder"] = gvTxn.Columns[i].HeaderText;
        //            //  txtSearch.Attributes["placeholder"] = gvTxn;
        //            txtSearch.CssClass = "search_textbox";
        //            txtSearch.ID = "txtsrch";
        //            //cell1.Controls.Add(txtSearch);
        //            gvTxn.Rows[0].Cells[gvTxn.Columns.Count - 1].Text = "";
        //            gvTxn.Rows[0].Cells[i].Controls.Add(txtSearch);
        //            gvTxn.Rows[0].CssClass = "td dupHead";
        //            gvTxn.Rows[0].Cells[0].Text = "Check";
        //        }
        //    }
        //}

        //public void gridview1databound2(bool reload)
        //{

        //    if (reload)
        //    {
        //        DataTable _datatable = new DataTable();
        //        for (int i = 0; i < GridView1.Columns.Count; i++)
        //        {
        //            Type v = GridView1.Columns[i].GetType();
        //            if (v == typeof(BoundField))
        //            {
        //                _datatable.Columns.Add(((BoundField)GridView1.Columns[i]).DataField);
        //            }
        //            else
        //            {
        //                _datatable.Columns.Add(GridView1.Columns[i].ToString());
        //            }

        //        }
        //        foreach (GridViewRow row in GridView1.Rows)
        //        {
        //            DataRow dr = _datatable.NewRow();
        //            for (int j = 0; j < GridView1.Columns.Count; j++)
        //            {
        //                if (!row.Cells[j].Text.Equals("&nbsp;"))
        //                {
        //                    Type v = GridView1.Columns[j].GetType();
        //                    if (v == typeof(BoundField))
        //                    {
        //                        dr[((BoundField)GridView1.Columns[j]).DataField] = row.Cells[j].Text;
        //                    }
        //                    else
        //                    {
        //                        dr[GridView1.Columns[j].ToString()] = row.Cells[j].Text;
        //                    }
        //                }

        //            }

        //            _datatable.Rows.Add(dr);
        //        }
        //        //if (GridView1.Rows.Count > 0)
        //        //{
        //        //    DataRow _dr = ((DataRow)_datatable.Rows[0]);
        //        //    int emptyCount = 0;
        //        //    int itemArrayCount = _dr.ItemArray.Length;
        //        //    foreach (var i in _dr.ItemArray) if (string.IsNullOrWhiteSpace(i.ToString())) emptyCount++;

        //        //    if (emptyCount == itemArrayCount) _datatable.Rows.RemoveAt(0);
        //        //}
        //        GridView1.DataSource = _datatable;
        //        GridView1.DataBind();
        //    }
        //    //GridViewRow row2 = new GridViewRow(0, 0, DataControlRowType.DataRow, DataControlRowState.Insert);
        //    //for (int i = 0; i < GridView1.Columns.Count; i++)
        //    //{

        //    //    TableCell cell1 = new TableCell();
        //    //    TextBox txtSearch1 = new TextBox();
        //    //    txtSearch1.Attributes["placeholder"] = GridView1.Columns[i].HeaderText;
        //    //    //  txtSearch.Attributes["placeholder"] = gvTxn;
        //    //    txtSearch1.CssClass = "search_textbox1";
        //    //    cell1.Controls.Add(txtSearch1);
        //    //    row2.Controls.Add(cell1);


        //    //    row2.Cells[0].Text = "Check";

        //    //}

        //    //GridView1.HeaderRow.Parent.Controls.AddAt(1, row2);

        //    if (GridView1.Rows.Count > 0)
        //    {
        //        for (int i = 0; i < GridView1.Columns.Count; i++)
        //        {
        //            //TableCell cell1 = new TableCell();
        //            TextBox txtSearch = new TextBox();
        //            txtSearch.Attributes["placeholder"] = GridView1.Columns[i].HeaderText;
        //            //  txtSearch.Attributes["placeholder"] = gvTxn;
        //            txtSearch.CssClass = "search_textbox1";
        //            txtSearch.ID = "txtsrch";
        //            //cell1.Controls.Add(txtSearch);
        //            GridView1.Rows[0].Cells[GridView1.Columns.Count - 1].Text = "";
        //            GridView1.Rows[0].Cells[i].Controls.Add(txtSearch);
        //            GridView1.Rows[0].CssClass = "td dupHead";
        //            GridView1.Rows[0].Cells[0].Text = "Check";
        //        }
        //    }
        //}

        protected void GridView1_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
           // Filter(1);
        }
        //protected void btnFilter_Click(object sender, EventArgs e)
        //{
        //    Filter(1);
        //}
        protected void btnGridClear_Click(object sender, EventArgs e)
        {
            Filter(1);
            //hdnStmtAmount.Value = "0";
            //hdnLedgerAmount.Value = "0";
            //lblstmtamt.Text = "0";
            //lblledgeramt.Text = "0";
            //hdnLedgerUnique.Value = "";
            //hdnStmtUnique.Value = "";
            //hdnLegerCount.Value = "";
            //hdnStmtCount.Value = "";
            //hdnStmtAmount.Value = "0.00";
            //hdnLedgerAmount.Value = "0.00";
            //hdnAmtDiffer.Value = "0.00";
            //lblledgeramt.Text = "0";
            //lblstmtamt.Text = "0";
            //Label3.Text = "0";
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            Response.Redirect("BRManual.aspx");
            hdnStmtAmount.Value = "0";
            hdnLedgerAmount.Value = "0";
            lblstmtamt.Text = "0";
            lblledgeramt.Text = "0";
            hdnLedgerUnique.Value = "";
            hdngv1idfr.Value = "";
            hdngv1crdr.Value = "";
            hdngvtcrdb.Value = "";
            hdngvtidfr.Value = "";
            hdnStmtUnique.Value = "";
            hdnLegerCount.Value = "";
            hdnStmtCount.Value = "";
            hdnStmtAmount.Value = "0.00";
            hdnLedgerAmount.Value = "0.00";
            hdnAmtDiffer.Value = "0.00";
            lblledgeramt.Text = "0";
            lblstmtamt.Text = "0";
            Label3.Text = "0";
            rbMatchtype.ClearSelection();
            lblcount.Text = "0";
            Label1.Text = "0";
            //txtAmtFromrng.Text = "";
            //txtAmtTorng.Text = "";
            //ddlaccno.ClearSelection();
            //ddltranstype.ClearSelection();
            txtEndTxnDate.Text = "";
            txtStartTxnDate.Text = "";
            ddlManualrecontype.SelectedValue = "--Select--";
         //   ddlProductType.SelectedValue = "0";
            if (objManRec.AccountNumber != "")
                ddlAccountNo.SelectedValue = "";
            GridView1.DataSource = null;
            GridView1.DataBind();
            gvTxn.DataSource = null;
            gvTxn.DataBind();
        }
        private void Filter(int PageIndex, string searchColumn = null, string searchTxt = null)
        {

            // objManRec.ddlDeviceType = ddlDeviceType.SelectedItem.Text.Trim();
            //if (objManRec.TxnType == "1")
            //    objManRec.TxnType = "1";
            //else if (objManRec.TxnType == "2")
            //    objManRec.TxnType = "2";
            //else
            //    objManRec.TxnType = "";

            //if (objManRec.TxnSearchFrmName == "LEDGER")
            //    objManRec.TxnSearchFrmName = "E2";
            //else if (objManRec.TxnSearchFrmName == "STATEMENT")
            //    objManRec.TxnSearchFrmName = "E13";
            //else
            //    objManRec.TxnSearchFrmName = "BOTH";
            //for (int i = 0; i < gvFilterNos.Rows.Count; i++)
            //{
            //    GridViewRow grFilterRow = gvFilterNos.Rows[i];
            //    System.Web.UI.WebControls.TextBox FieldVal = (System.Web.UI.WebControls.TextBox)grFilterRow.Cells[1].FindControl("txtFieldValue");
            //    if (FieldVal.Text.Trim() != "")
            //    {
            //        if (objManRec.Nos != "")
            //            objManRec.Nos = objManRec.Nos + "|" + grFilterRow.Cells[0].Text.Replace("&nbsp;", "") + "~" + FieldVal.Text.Trim();
            //        else
            //            objManRec.Nos = grFilterRow.Cells[0].Text.Replace("&nbsp;", "") + "~" + FieldVal.Text.Trim();
            //    }
            //}
            //Txn Present or Absent
            //objManRec.TxnPresentAbsent = string.Empty;
            //for (int i = 0; i < gvTxnPresentAbsent.Rows.Count; i++)
            //{
            //    GridViewRow grFilterRow = gvTxnPresentAbsent.Rows[i];
            //    DropDownList ddlVal = (DropDownList)grFilterRow.Cells[2].FindControl("ddlTxnPresentAbsent");
            //    if (ddlVal.SelectedValue != "0")
            //    {
            //        if (grFilterRow.Cells[1].Text == "NOSTRO")
            //        {
            //            grFilterRow.Cells[1].Text = "MEMBER";
            //        }
            //        if (objManRec.TxnPresentAbsent != "")
            //            objManRec.TxnPresentAbsent = objManRec.TxnPresentAbsent + "|" + grFilterRow.Cells[1].Text.Replace("&nbsp;", "") + "~" + ddlVal.SelectedValue.Trim();
            //        else
            //            objManRec.TxnPresentAbsent = grFilterRow.Cells[1].Text.Replace("&nbsp;", "") + "~" + ddlVal.SelectedValue.Trim();

            //        if (grFilterRow.Cells[1].Text == "MEMBER")
            //        {
            //            grFilterRow.Cells[1].Text = "NOSTRO";
            //        }
            //    }
            //}

            //DataView dv = new DataView(dt);
            //dv.RowFilter = "ENTITY='STATEMENT'";

            //gvTxn.DataSource = dv;
            //gvTxn.DataBind();
            ////GridView2.DataSource = dt;
            ////GridView2.DataBind();
            ////GridView2.HeaderRow.Parent.Controls.AddAt(1, row);
            //DataView dv1 = new DataView(dt);
            //dv1.RowFilter = "ENTITY='ENCOLLECT'";
            //GridView1.DataSource = dv1;
            //GridView1.DataBind();
            //if (objManRec.TxnNature == "2" || objManRec.TxnNature == "0")
            //{
            //    if (ddlManualrecontype.SelectedValue == "1")
            //    {
            //        DataView dv = new DataView(dt);
            //        dv.RowFilter = "ENTITY='STATEMENT'";

            //        gvTxn.DataSource = dv;
            //        gvTxn.DataBind();
            //        //GridView2.DataSource = dt;
            //        //GridView2.DataBind();
            //        //GridView2.HeaderRow.Parent.Controls.AddAt(1, row);
            //        DataView dv1 = new DataView(dt);
            //        dv1.RowFilter = "ENTITY='ENCOLLECT'";
            //        GridView1.DataSource = dv1;
            //        GridView1.DataBind();

            //        totalEncolectCount = "" + dv.Count;
            //        totalLedgerCount = "" + dv1.Count;

            //    }
            //    else
            //    {
            //        DataView dv = new DataView(dt);
            //        dv.RowFilter = "ENTITY='STATEMENT'";

            //        gvTxn.DataSource = dv;
            //        gvTxn.DataBind();
            //        //GridView2.DataSource = dt;
            //        //GridView2.DataBind();
            //        //GridView2.HeaderRow.Parent.Controls.AddAt(1, row);
            //        DataView dv1 = new DataView(dt);
            //        dv1.RowFilter = "ENTITY='GL'";

            //        GridView1.DataSource = dv1;
            //        GridView1.DataBind();

            //        totalEncolectCount = "" + dv.Count;
            //        totalLedgerCount = "" + dv1.Count;
            //    }
            //}
            //else if (objManRec.TxnNature != "0")
            //{
            //    DataView dv = new DataView(dt);
            //    dv.RowFilter = "ENTITY='STATEMENT'";

            //    gvTxn.DataSource = dv;
            //    gvTxn.DataBind();

            //    totalEncolectCount = "" + dv.Count;
            //    totalLedgerCount = "" + 0;
            //}
            try
            {
                //ddlTxnNature.SelectedItem.Text = "Different Entity";
                rbMatchtype.ClearSelection();
                rbMatchtype.Items.FindByValue("1").Selected = true; ;
                //ddlTxnNature.Items.FindByText("Different Entity").Selected = true;
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //PopulatePager(RecCnt, PageIndex);
            //lblcount.Text = "0";
            //lblswiftcnt.Text = "0";
            //lblstmtamt.Text = "0";
            //lblstmtunique.Text = "0";
            // Label1.Text = "0";
            //lblledgercnt.Text = "0";
            //lblledgeramt.Text = "0";
            //lbllegerunique.Text = "0";
            //lblEntity.Visible = true;
            // ddlTxnNature.Visible = true;
            hdnStmtAmount.Value = "0";
            hdnLedgerAmount.Value = "0";
            lblstmtamt.Text = "0";
            lblledgeramt.Text = "0";
            hdnLedgerUnique.Value = "";
            hdngv1idfr.Value = "";
            hdngv1crdr.Value = "";
            hdngvtcrdb.Value = "";
            hdngvtidfr.Value = "";
            hdnStmtUnique.Value = "";
            hdnLegerCount.Value = "";
            hdnStmtCount.Value = "";
            hdnStmtAmount.Value = "0.00";
            hdnLedgerAmount.Value = "0.00";
            hdnAmtDiffer.Value = "0.00";
            lblledgeramt.Text = "0";
            lblstmtamt.Text = "0";
            Label3.Text = "0";
            // rbMatchtype.ClearSelection();
            lblcount.Text = "0";
            Label1.Text = "0";
            txtSearch.Text = "";
            GridView1.DataSource = null;
                GridView1.DataBind();
                gvTxn.DataSource = null;
                gvTxn.DataBind();


            // ddlTxnNature.ClearSelection();
            //RadioButtonList1.ClearSelection();
            //ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "someFunction()", true);
            //}
            //else
            //{
            //    AlertMsg = "There's no data for that Account and Product basis.";
            //    if (AlertMsg != "")
            //    {
            //        ShowMsg(AlertMsg);
            //        // Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "CheckAllProject()", true);
            //        // ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "CheckAllProject('" + AlertMsg + "')", true);
            //    }
            //}
            //gvtxndatabound();
            //if (objManRec.TxnNature == "2" || objManRec.TxnNature == "0")
            //{
            //    gridview1databound();
            //}
            //else
            //{
            //    GridView1.DataSource = null;
            //    GridView1.DataBind();
            //}
        }


        protected void gvTxn_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (this.gvTxn.Rows.Count > 0)
            {
                gvTxn.UseAccessibleHeader = true;
                gvTxn.HeaderRow.TableSection = TableRowSection.TableHeader;
                // GridView1.FooterRow.TableSection = TableRowSection.TableFooter;  
            }
        }
        protected void gvChildTxn_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            e.Row.Cells[0].Style.Add("display", "none");
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

            }
        }
        protected void chkSelect_OnCheckChanged(object sender, EventArgs e)
        {
            int count = 0;

            AlertMsg = "";

            double d = 0;
            foreach (GridViewRow GvRow in gvTxn.Rows)
            {
                if (((System.Web.UI.WebControls.CheckBox)GvRow.FindControl("chkSelect")).Checked)
                {
                    if (GvRow.Cells[8].Text == "D")
                    {
                        d += Convert.ToDouble(GvRow.Cells[5].Text);
                    }
                    else
                    {
                        d -= Convert.ToDouble(GvRow.Cells[5].Text);
                    }
                    statement_unique_id += GvRow.Cells[3].Text + ",";
                    count++;
                }
                //if()
                // lblcount.Text = Convert.ToString(count);
                //lblswiftcnt.Text = Convert.ToString(count);
                //lblstmtamt.Text = d.ToString();
                statement_unique_id.TrimEnd(',');
                // lblstmtunique.Text = statement_unique_id.TrimEnd(',');
                // txtSearch.Text = "";
            }
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Search_Gridview(" + txtSearch.Text + ");", true);
        }

        protected void btnManualRecon_Click(object sender, EventArgs e)
        {
            string Present = string.Empty;
            try
            {

                if (ddlTxnNature.SelectedItem.Text != "Reconcile")
                {
                    string AmountDiff = hdnAmtDiffer.Value.Replace(",", "");
                    string type = hdngvtidfr.Value.Replace(",", "");
                    string type1 = hdngv1idfr.Value.Replace(",", "");

                    string chkcredit = hdngvtcrdb.Value.Trim(',');
                    string chkcredit1 = hdngv1crdr.Value.Trim(',');
                    string cntstmt = objManRec.checkstatement(hdnStmtUnique.Value.Trim(','), hdnStmt_entity.Value.Trim(','));
                    string cntstmt1 = objManRec.checkledger(hdnLedgerUnique.Value.Trim(','), hdnLedger_entity.Value.Trim(','));
                    int countstmt = Convert.ToInt32(cntstmt);
                    int countledger = Convert.ToInt32(cntstmt1);
                    string[] cdcount = new string[100];
                    string[] cdcount1 = new string[100];
                    cdcount = chkcredit.Split(',');
                    cdcount1 = chkcredit1.Split(',');
                    
                    string credit = hdngvtcrdb.Value.Replace(",", "");
                    string credit1 = hdngv1crdr.Value.Replace(",", "");

                    string cc = hdngvtremark.Value;
                    string dd = hdngv1remark.Value;
                    string txnnature = hdnbrtxnnature.Value.Replace(",", "");

                    if (AmountDiff != "0.00")
                    {
                        //  if (objManRec.CheckTollarance(AmtDifferenceEntity, Tollarance, hdnAmtDiffer.Value.Replace("-", "")))
                        AlertMsg = "The Difference amount Should be Zero.Kindly make it zero";
                    }

                    //if ((credit.Contains("D") && !credit1.Contains("C")) || (credit.Contains("C") && !credit1.Contains("D")))
                    //{
                    //    AlertMsg = AlertMsg + "CREDIT SHOULD BE MATCHED WITH DEBIT";
                    //}
                    //if ((type.Contains("VF") && type1.Contains("RETAI")) || (type.Contains("RETAI") && type1.Contains("VF")))
                    //{
                    //    AlertMsg = AlertMsg + "VF SHOULD NOT BE MATCHED WITH RETAIL";
                    //}
                    if ((countstmt != cdcount.Length && txnnature != "1") || (countledger != cdcount1.Length && txnnature != "1"))
                    {

                        AlertMsg = AlertMsg + "Transaction already selected by another person";
                    }


                    if ((AlertMsg == ""))
                    {
                        ManipulateBR("MR", hdnStmtUnique.Value.Trim(','), hdnLedgerUnique.Value.Trim(','), hdnStmt_entity.Value.Trim(','), hdnLedger_entity.Value.Trim(','), hdngvtremark.Value.Trim(','), hdngv1remark.Value.Trim(','), hdnbkstaccno.Value.Trim(','), hdnglenaccno.Value.Trim(','));
                        //objManRec.Manual_Recon(Session["FinId"].ToString(), hdnLedgerUnique.Value, hdnStmtUnique.Value, "MANUAL", Present, string.Empty, unique, hdnAmtDiffer.Value.Replace("-", ""), AmtDifferenceEntity, drcr, Tollarance, sno, matchtype, AmountDiffFlag);
                        AlertMsg = "Manual Recon Complete Successfully.";
                        txtSearch.Text = "";
                        //ShowMsg(AlertMsg);
                        lblEntity.Visible = false;
                        //   ddlTxnNature.Visible = false;
                    //    Filter(1);
                        hdnLedgerUnique.Value = "";
                        hdnStmtUnique.Value = "";
                        hdngv1idfr.Value = "";
                        hdngv1crdr.Value = "";
                        hdngvtcrdb.Value = "";
                        hdngvtidfr.Value = "";
                        hdnLegerCount.Value = "";
                        hdnStmtCount.Value = "";
                        hdnStmtAmount.Value = "0.00";
                        hdnLedgerAmount.Value = "0.00";
                        hdnAmtDiffer.Value = "0.00";
                        lblledgeramt.Text = "0";
                        lblstmtamt.Text = "0";
                        Label3.Text = "0";
                        lblcount.Text = "0";
                        Label1.Text = "0";
                        txtSearch.Text = "";
                        txtRemarks.Text = "";
                        //ddlTxnNature.ClearSelection();
                        RadioButtonList1.ClearSelection();
                        if (AlertMsg != "")
                        {
                            ShowMsg(AlertMsg);
                            // Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "CheckAllProject()", true);
                            // ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "CheckAllProject('" + AlertMsg + "')", true);

                        }
                    }
                    else
                    {
                        if (AlertMsg != "")
                        {
                            ShowMsg(AlertMsg);
                            // Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "CheckAllProject()", true);
                            // ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "CheckAllProject('" + AlertMsg + "')", true);
                            Filter(1);
                        }
                    }
                    //rbMatchtype.ClearSelection();
                    //}
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }

        }

        protected void gvTxn_RowCreated(object sender, GridViewRowEventArgs e)
        {
            //GridView gv = sender as GridView;
            // GridViewRow extraHeader1 = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            //if (e.Row.RowType == DataControlRowType.Header)
            //{

            //         for (int i = 0; i < gvTxn.Columns.Count; i++)
            //{

            //    TableHeaderCell cell = new TableHeaderCell();
            //    TextBox txtSearch1 = new TextBox();
            //    txtSearch1.Attributes["placeholder"] = GridView1.Columns[i].HeaderText;
            //    //  txtSearch.Attributes["placeholder"] = gvTxn;
            //    txtSearch1.CssClass = "search_textbox1";
            //    cell.Controls.Add(txtSearch1);
            //    row.Controls.Add(cell);


            //   row.Cells[0].Text = "Check";

            //}

            //    }

            //    gv.Controls[0].Controls.AddAt(0, extraHeader1);

            //if (e.Row.RowType == DataControlRowType.Header)
            //{
            //    string txt = e.Row.Cells[1].Text.ToString();
            //    string txt2 = txt;
            //}
            //else if (e.Row.RowType == DataControlRowType.EmptyDataRow)
            //{
            //    string txt = e.Row.Cells[1].Text.ToString();
            //    string txt2 = txt;
            //}
            //else if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    string txt = e.Row.Cells[1].Text.ToString();
            //    string txt2 = txt;
            //}

        }
        //protected void gvTxn_OnRowDataBound(Object sender, EventArgs e))
        //{
        //    GridViewRow row = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal);
        //    for (int i = 0; i < gvTxn.Columns.Count; i++)
        //    {
        //        TableHeaderCell cell = new TableHeaderCell();
        //        if (i == gvTxn.Columns.Count - 1)
        //        {
        //            TextBox txtSearch = new TextBox();
        //            txtSearch.Attributes["placeholder"] = gvTxn.Columns[i].HeaderText;
        //            txtSearch.CssClass = "search_textbox";
        //            cell.Controls.Add(txtSearch);
        //        }

        //        row.Controls.Add(cell);
        //    }
        //    gvTxn.HeaderRow.Parent.Controls.AddAt(1, row);

        //    //if (e.Row.RowType == DataControlRowType.DataRow)
        //    //{
        //    //    // do your stuffs here, for example if column risk is your third column:
        //    //    if (e.Row.Cells[3].Text == "2222")
        //    //    {
        //    //        //dataGridView1.Rows[2].DefaultCellStyle.BackColor = Color.Yellow;
        //    //       // e.Row.BackColor = System.Drawing.Color.Red;
        //    //        //e.Row.ForeColor = System.Drawing.Color.YellowGreen;
        //    //      //  e.Row.Cells[3].ForeColor = System.Drawing.Color.Red;
        //    //       // e.Row.Attributes["style"] = "background-color:yellow";
        //    //        e.Row.CssClass = "highlightRow";
        //    //    }
        //    //    if (e.Row.Cells[3].Text == "2221")
        //    //    {
        //    //        e.Row.BackColor = System.Drawing.Color.YellowGreen;
        //    //        e.Row.Attributes["style"] = "background-color:red";
        //    //       // e.Row.ForeColor = System.Drawing.Color.YellowGreen;
        //    //    }

        //    //}
        //}

        protected void GridView1_OnRowDataBound(Object sender, GridViewRowEventArgs e)
        {
            if (this.GridView1.Rows.Count > 0)
            {
                GridView1.UseAccessibleHeader = true;
                GridView1.HeaderRow.TableSection = TableRowSection.TableHeader;
                // GridView1.FooterRow.TableSection = TableRowSection.TableFooter;  
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // do your stuffs here, for example if column risk is your third column:
                if (e.Row.Cells[3].Text == "2222")
                {
                    e.Row.BackColor = System.Drawing.Color.Blue;
                }
            }
        }
        //protected void ddlProductType_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if ((ddlManualrecontype.SelectedValue == "1" && ddlProductType.SelectedItem.Text != "--Select--" && ddlTransactionNature.SelectedValue == "0") || (ddlManualrecontype.SelectedValue == "1" && ddlProductType.SelectedItem.Text != "" && ddlTransactionNature.SelectedValue == "0"))
        //    {
        //        string columnName = "STMT_EN_ACC";
        //        objManRec.BindAccountNumber(ddlAccountNo, ddAccountNo1, ddlProductType.SelectedItem.Text.ToString().Trim(), Session["FinId"].ToString(), PageName, false, columnName);
        //    }
        //    else if ((ddlManualrecontype.SelectedValue == "2" && ddlProductType.SelectedItem.Text != "--Select--" && ddlTransactionNature.SelectedValue == "0") || (ddlManualrecontype.SelectedValue == "2" && ddlProductType.SelectedItem.Text != "" && ddlTransactionNature.SelectedValue == "0"))
        //    {

        //        string columnName = "STMT_EN_ACC,GL_ACC";
        //        objManRec.BindAccountNumber(ddlAccountNo, ddAccountNo1, ddlProductType.SelectedItem.Text.ToString().Trim(), Session["FinId"].ToString(), PageName, false, columnName);
        //        ddAccountNo1.Enabled = false;
        //    }
        //    else if ((ddlManualrecontype.SelectedValue == "2" && ddlProductType.SelectedItem.Text != "--Select--" && ddlTransactionNature.SelectedValue == "1") || (ddlManualrecontype.SelectedValue == "2" && ddlProductType.SelectedItem.Text != "" && ddlTransactionNature.SelectedValue == "1"))
        //    {

        //        string columnName = "REVERSALGL";
        //        objManRec.BindAccountNumber(ddlAccountNo, ddAccountNo1, ddlProductType.SelectedItem.Text.ToString().Trim(), Session["FinId"].ToString(), PageName, false, columnName);
        //        ddAccountNo1.Enabled = true;
        //        ddlAccountNo.Enabled = false;
        //    }

        //    else if ((ddlManualrecontype.SelectedValue == "3" && ddlProductType.SelectedItem.Text != "--Select--" ) || (ddlManualrecontype.SelectedValue == "3" && ddlProductType.SelectedItem.Text != ""  ))
        //    {
        //        string columnName = "BR_NEFT";
        //        objManRec.BindAccountNumber(ddlAccountNo, ddAccountNo1, ddlProductType.SelectedItem.Text.ToString().Trim(), Session["FinId"].ToString(), PageName, false, columnName);

        //    }
        //    //else if ((ddlManualrecontype.SelectedValue == "3" && ddlProductType.SelectedItem.Text != "--Select--") || (ddlManualrecontype.SelectedValue == "3" && ddlProductType.SelectedItem.Text != "" ))
        //    //{
        //    //    string columnName = "BR_NEFTREVERSAL";
        //    //    objManRec.BindAccountNumber(ddlAccountNo, ddAccountNo1, ddlProductType.SelectedItem.Text.ToString().Trim(), Session["FinId"].ToString(), PageName, false, columnName);

        //    //}
        //    hdnStmtAmount.Value = "0";
        //    hdnLedgerAmount.Value = "0";
        //    lblstmtamt.Text = "0";
        //    lblledgeramt.Text = "0";
        //    hdnLedgerUnique.Value = "";
        //    hdngv1idfr.Value = "";
        //    hdngv1crdr.Value = "";
        //    hdngvtcrdb.Value = "";
        //    hdngvtidfr.Value = "";
        //    hdnStmtUnique.Value = "";
        //    hdnLegerCount.Value = "";
        //    hdnStmtCount.Value = "";
        //    hdnStmtAmount.Value = "0.00";
        //    hdnLedgerAmount.Value = "0.00";
        //    hdnAmtDiffer.Value = "0.00";
        //    lblledgeramt.Text = "0";
        //    lblstmtamt.Text = "0";
        //    Label3.Text = "0";
        //    lblcount.Text = "0";
        //    Label1.Text = "0";
        //    txtSearch.Text = "";
        //}
        protected void ddlAccountNo_SelectedIndexChanged(object sender, EventArgs e)
        {

            gvTxnbind();

        }

        protected void gvTxnbind()
        {

            string columnName = string.Empty;
            objManRec.AccountNumber = "";
            objManRec.AccountNumber1 = "";
            objManRec.TxnFromDate = txtStartTxnDate.Text.Trim();
            objManRec.TxnToDate = txtEndTxnDate.Text.Trim();
            objManRec.ManualReconType = ddlManualrecontype.SelectedValue;
            objManRec.TxnNature = ddlTransactionNature.SelectedValue.Trim();
            objManRec.AccountNumber = ddlAccountNo.SelectedItem.Text.ToString().Trim();
            //  objManRec.ProductType = ddlProductType.SelectedItem.Text.ToString().Trim();
            //if (ddlProductType.SelectedItem.Text != "Select Prod Type")
            //{

            //   

            //}

            if (objManRec.ManualReconType == "1" || objManRec.ManualReconType == "3")
            {
                objManRec.entityName = "STATEMENT";
            }
            if (objManRec.ManualReconType == "2" && ddlTransactionNature.SelectedValue == "0")
            {
                objManRec.entityName = "STATEMENT";
                ddAccountNo1.Enabled = true;
                columnName = "GL";
                objManRec.BindAccountNumber(ddlAccountNo, ddAccountNo1, Session["FinId"].ToString(), PageName, false, columnName);

            }

            int PageIndex = 0;
            DataTable dt = objManRec.BindTxnRootGrid(HttpContext.Current.Session["FinId"].ToString(), ddlManualrecontype.SelectedValue, PageIndex, Convert.ToInt32(ddlPageSize.SelectedValue), out RecCnt, Session["Mode"].ToString(), objManRec.entityName);



            gvTxn.DataSource = dt;

            gvTxn.DataBind();
            totalEncolectCount = "" + (dt.Rows.Count);
            totalLedgerCount = "" + (GridView1.Rows.Count);

            lblcount.Text = "0";

            hdnStmtAmount.Value = "0";
            lblstmtamt.Text = "0";
            hdnStmtUnique.Value = "";
            lblstmtamt.Text = "0";
            hdnStmtCount.Value = "";
            hdnStmtAmount.Value = "0.00";
            hdngvtcrdb.Value = "";
            hdngvtidfr.Value = "";
            Label3.Text = "0";

        }

        //protected void ddlbankname_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    objManRec.BindProductType(ddlbankname, ddlProductType, Session["FinId"].ToString(), PageName, false);
        //    //  objManRec.BindTransactionNature(ddlTransactionNature, Session["FinId"].ToString(), PageName);
        //    ddlTransactionNature.SelectedValue = "0";
        //    ddAccountNo1.Enabled = true;
        //    ddlAccountNo.Enabled = true;
        //    ddAccountNo1.SelectedValue = "0";
        //    ddlAccountNo.SelectedValue = "0";
        //}
        protected void ddlAccountNo1_SelectedIndexChanged(object sender, EventArgs e)
        {

            gridview1bind();
        }

        private void gridview1bind()
        {

            objManRec.AccountNumber = "";
            objManRec.AccountNumber1 = "";
            objManRec.TxnFromDate = txtStartTxnDate.Text.Trim();
            objManRec.TxnToDate = txtEndTxnDate.Text.Trim();
            objManRec.ManualReconType = ddlManualrecontype.SelectedValue;
            objManRec.TxnNature = ddlTransactionNature.SelectedValue.Trim();
            objManRec.AccountNumber = ddAccountNo1.SelectedItem.Text.ToString().Trim();
            //objManRec.ProductType = ddlProductType.SelectedItem.Text.ToString().Trim();
            //if (ddlProductType.SelectedItem.Text != "Select Prod Type")
            //{



            //}
            if (objManRec.ManualReconType == "1" || objManRec.ManualReconType == "3")
            {
                objManRec.entityName = "ENCOLECT";
            }
            if (objManRec.ManualReconType == "2")
            {
                objManRec.entityName = "GL";
            }

            int PageIndex = 0;
            DataTable dt = objManRec.BindTxnRootGrid(HttpContext.Current.Session["FinId"].ToString(), ddlManualrecontype.SelectedValue, PageIndex, Convert.ToInt32(ddlPageSize.SelectedValue), out RecCnt, Session["Mode"].ToString(), objManRec.entityName);

            GridView1.DataSource = dt;
            GridView1.DataBind();


            totalLedgerCount = "" + (dt.Rows.Count);
            totalEncolectCount = "" + (gvTxn.Rows.Count);


            //try
            //{
            //    //ddlTxnNature.SelectedItem.Text = "Different Entity";
            //    rbMatchtype.ClearSelection();
            //    rbMatchtype.Items.FindByValue("1").Selected = true; ;
            //    //ddlTxnNature.Items.FindByText("Different Entity").Selected = true;
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}





            hdnLedgerAmount.Value = "0";
            lblledgeramt.Text = "0";
            hdnLedgerUnique.Value = "";
            hdnLegerCount.Value = "";
            hdnLedgerAmount.Value = "0.00";
            lblledgeramt.Text = "0";
            hdngv1idfr.Value = "";
            hdngv1crdr.Value = "";
            hdnAmtDiffer.Value = "0.00";
            Label1.Text = "0";

            Label3.Text = "0";
            //if (ddAccountNo1.SelectedValue != "0" && ddlAccountNo.SelectedValue != "0")
            //{

            //    gridview1databound();
            //    gvtxndatabound1();
            //}
            //else
            //{

            //    gridview1databound();
            //}
            //if (ddAccountNo1.SelectedValue != "0" && ddlAccountNo.SelectedValue != "0")
            //{

            //    gridview1databound2(false);
            //    gvtxndatabound2(true);
            //}
            //else
            //{

            //    gridview1databound2(false);
            //}

            // gridview1databound2(false);
            // gvtxndatabound2(true);

            //gvtxndatabound();

        }
        protected void ddlManualrecontype_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((ddlManualrecontype.SelectedValue == "1" && ddlTransactionNature.SelectedValue == "0") || (ddlManualrecontype.SelectedValue == "1"  && ddlTransactionNature.SelectedValue == "0"))
            {
                string columnName = "STMT_EN_ACC";
                objManRec.BindAccountNumber(ddlAccountNo, ddAccountNo1,  Session["FinId"].ToString(), PageName, false, columnName);
            }
            else if ((ddlManualrecontype.SelectedValue == "2"  && ddlTransactionNature.SelectedValue == "0") || (ddlManualrecontype.SelectedValue == "2"  && ddlTransactionNature.SelectedValue == "0"))
            {

                string columnName = "STMT_EN_ACC,GL_ACC";
                objManRec.BindAccountNumber(ddlAccountNo, ddAccountNo1, Session["FinId"].ToString(), PageName, false, columnName);
                ddAccountNo1.Enabled = false;
            }
            else if ((ddlManualrecontype.SelectedValue == "2" && ddlTransactionNature.SelectedValue == "1") || (ddlManualrecontype.SelectedValue == "2" && ddlTransactionNature.SelectedValue == "1"))
            {

                string columnName = "REVERSALGL";
                objManRec.BindAccountNumber(ddlAccountNo, ddAccountNo1,  Session["FinId"].ToString(), PageName, false, columnName);
                ddAccountNo1.Enabled = true;
                ddlAccountNo.Enabled = false;
            }

            else if ((ddlManualrecontype.SelectedValue == "3" ) || (ddlManualrecontype.SelectedValue == "3" ))
            {
                string columnName = "BR_NEFT";
                objManRec.BindAccountNumber(ddlAccountNo, ddAccountNo1, Session["FinId"].ToString(), PageName, false, columnName);

            }
            //else if ((ddlManualrecontype.SelectedValue == "3" && ddlProductType.SelectedItem.Text != "--Select--") || (ddlManualrecontype.SelectedValue == "3" && ddlProductType.SelectedItem.Text != "" ))
            //{
            //    string columnName = "BR_NEFTREVERSAL";
            //    objManRec.BindAccountNumber(ddlAccountNo, ddAccountNo1, ddlProductType.SelectedItem.Text.ToString().Trim(), Session["FinId"].ToString(), PageName, false, columnName);

            //}
            hdnStmtAmount.Value = "0";
            hdnLedgerAmount.Value = "0";
            lblstmtamt.Text = "0";
            lblledgeramt.Text = "0";
            hdnLedgerUnique.Value = "";
            hdngv1idfr.Value = "";
            hdngv1crdr.Value = "";
            hdngvtcrdb.Value = "";
            hdngvtidfr.Value = "";
            hdnStmtUnique.Value = "";
            hdnLegerCount.Value = "";
            hdnStmtCount.Value = "";
            hdnStmtAmount.Value = "0.00";
            hdnLedgerAmount.Value = "0.00";
            hdnAmtDiffer.Value = "0.00";
            lblledgeramt.Text = "0";
            lblstmtamt.Text = "0";
            Label3.Text = "0";
            lblcount.Text = "0";
            Label1.Text = "0";
            txtSearch.Text = "";
            ddlTransactionNature.SelectedValue = "0";
            ddAccountNo1.Enabled = true;
            ddlAccountNo.Enabled = true;
            ddAccountNo1.SelectedValue = "0";
            ddlAccountNo.SelectedValue = "0";
            gvTxn.DataSource = null;
            gvTxn.DataBind();
            GridView1.DataSource = null;
            GridView1.DataBind();
 
        }
        protected void ddlTransactionNature_SelectedIndexChanged(object sender, EventArgs e)
        {
                // ddlManualrecontype.SelectedValue = "1";
                ddlAccountNo.Enabled = false;
                if (ddlManualrecontype.SelectedValue == "1" && ddlTransactionNature.SelectedValue=="1")
                {
                    ddAccountNo1.Enabled = false;
                    ddlAccountNo.Enabled = true;
                }
                
                else if ((ddlManualrecontype.SelectedValue == "2"  && ddlTransactionNature.SelectedValue == "0") || (ddlManualrecontype.SelectedValue == "2" && ddlTransactionNature.SelectedValue == "0"))
                {

                    string columnName = "STMT_EN_ACC,GL_ACC";
                    objManRec.BindAccountNumber(ddlAccountNo, ddAccountNo1,  Session["FinId"].ToString(), PageName, false, columnName);
                    ddAccountNo1.Enabled = false;
                    ddlAccountNo.Enabled = true;
                }
                else if ((ddlManualrecontype.SelectedValue == "2"  && ddlTransactionNature.SelectedValue == "1") || (ddlManualrecontype.SelectedValue == "2" &&  ddlTransactionNature.SelectedValue == "1"))
                {

                    string columnName = "REVERSALGL";
                    objManRec.BindAccountNumber(ddlAccountNo, ddAccountNo1, Session["FinId"].ToString(), PageName, false, columnName);
                    ddAccountNo1.Enabled = true;
                    ddlAccountNo.Enabled = false;
                    gvTxn.DataSource = null;
                    gvTxn.DataBind();
                    GridView1.DataSource = null;
                    GridView1.DataBind();
                }

            else
            {
                ddAccountNo1.Enabled = true;
                ddlAccountNo.Enabled = true;
            }
            gvTxn.DataSource = null;
            gvTxn.DataBind();
            GridView1.DataSource = null;
            GridView1.DataBind();
        }

        protected void GridView1chkSelect_OnCheckChanged(object sender, EventArgs e)
        {
            int count = 0;

            double d = 0;
            AlertMsg = "";
            foreach (GridViewRow GvRow in GridView1.Rows)
            {
                if (((System.Web.UI.WebControls.CheckBox)GvRow.FindControl("GridView1chkSelect")).Checked)
                {

                    if (GvRow.Cells[8].Text == "D")
                    {
                        d += Convert.ToDouble(GvRow.Cells[5].Text);
                    }
                    else
                    {
                        d -= Convert.ToDouble(GvRow.Cells[5].Text);
                    }
                    ledger_unique_id += GvRow.Cells[3].Text + ",";
                    count++;
                }
                //Label1.Text = Convert.ToString(count);               
                //lblledgercnt.Text = Convert.ToString(count);
                //lblledgeramt.Text = d.ToString();
                ledger_unique_id.TrimEnd(',');
                //lbllegerunique.Text = ledger_unique_id.TrimEnd(',');
                // txtSearch.Text = "";
            }
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Search_Gridview(" + txtSearch + ");", true);
        }
        protected void ddlTxnNature_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlTxnNature.SelectedItem.Value == "A")
            {
                RadioButtonList1.Visible = true;
            }
            else if (ddlTxnNature.SelectedItem.Value == "B")
            {
                RadioButtonList1.Visible = false;
            }
            else
            {
                RadioButtonList1.Visible = false;
            }


        }
        protected void ddlResponseType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddl = (DropDownList)sender;
            GridViewRow row = (GridViewRow)ddl.NamingContainer;
            System.Web.UI.WebControls.TextBox txt = (System.Web.UI.WebControls.TextBox)row.FindControl("txtResposeCode");
            txt.Text = "";
            if (ddl.SelectedValue != "0")
                txt.Text = objManRec.GetResponseCode(Session["FinId"].ToString(), row.Cells[0].Text.Replace("&nbsp;", ""), ddl.SelectedValue);

        }
        protected void ddlBankType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //objManRec.SetTxnViewerKeyToSession(ddlBankType.SelectedItem.Value.ToString());
            //  objManRec.BindManualTxnType(ddlTransactionType);

            // objManRec.BindNetwork(ddlNetworkName, ddlBankType.SelectedItem.Value.ToString(), PageName);
            //objManRec.BindTransactionNature(ddlTransactionNature, ddlBankType.SelectedItem.Value.ToString(), PageName);

            // objManRec.BindFilterNos(gvFilterNos);
            // objManRec.BindEntityMergedNetwork(ddlTxnSearchFrm, ddlBankType.SelectedItem.Value.ToString(), PageName);
            // gvTxnPresentAbsent.DataSource = objManRec.BindEntityMergedNetwork(ddlBankType.SelectedItem.Value.ToString(), PageName);
            //  gvTxnPresentAbsent.DataBind();           
            //objManRec.BindReasonCode(ddlRemarks, ddlBankType.SelectedItem.Value.ToString(), PageName);
            //ddlRemarks.Items.RemoveAt(0);
            //ddlRemarks.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select Remarks--", "0"));
            //ddlRemarks.Items.Add("OTHERS");
            //Filter(1);
        }

        //protected void ddlManualrecontype_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    GridView1.DataSource = null;
        //    GridView1.DataBind();
        //    gvTxn.DataSource = null;
        //    gvTxn.DataBind();
        //}


        //protected void ddlnostroTransactionType_SelectedIndexChanged(object sender, EventArgs e)
        //{

        //    if (ddlnostroTransactionType.SelectedValue == "7")
        //    {
        //        //div2.Visible = false;
        //        //div6.Visible = false;
        //    }
        //    else if (ddlnostroTransactionType.SelectedValue == "8")
        //    {
        //        //div6.Visible = true;
        //        //div2.Visible = false;
        //    }
        //    else
        //    {
        //        //div2.Visible = false;
        //        //div6.Visible = false;
        //    }

        //}        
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
        //Manual Reconciliation
        protected void btnDeauthTxn_Click(object sender, EventArgs e)
        {
            //Deauth for manual reconcilation
            Manipulate("MRR");


        }

        protected void btnMatchTxn_Click(object sender, EventArgs e)
        {
            objManRec.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), PageName, "Manual Reconciliation Button Clicked");
            //  Manipulate(ddlnostroTransactionType.SelectedValue);
            objManRec.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), PageName, "Manual Reconciliation done Successfully");
        }
        protected void btnamtdiff_Click(object sender, EventArgs e)
        {

            //   AmountdiffTransaction();
        }
        protected void btnSaveTC_Click(object sender, EventArgs e)
        {
            ManualEntryTranscation();
        }
        protected void BtnRollback_Click(object sender, EventArgs e)
        {

            //  RollBackTransaction();
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        //private void RollBackTransaction()
        //{
        //    string Msg = string.Empty;
        //    if (ddlTransactionType.SelectedValue == "1" && ddlnostroTransactionType.SelectedValue == "0")
        //    {
        //        foreach (GridViewRow GvRow in gvTxn.Rows)
        //        {
        //            if (((System.Web.UI.WebControls.CheckBox)GvRow.FindControl("chkSelect")).Checked)
        //            {
        //                //A.TXN_UNIQUE_ID AS LERGER_UNIQUE_ID,TO_CHAR(A.TXN_DATE,''dd-MON-YY'') AS LERGER_DATE,A.AMOUNT_SOURCE AS LERGER_AMOUNT,A.CURRENCY_CODE_2 AS LERGER_CURRENCY,A.AC_NUM1 AS LERGER_ACC_NO,A.TXN_IDENTIFIER AS LERGER_DR_CR,A.REFNUM_2 AS LERGER_OWN_REF,A.REFNUM_3 AS LERGER_TXN_REF,
        //                //B.TXN_UNIQUE_ID AS SWIFT_UNIQUE_ID,TO_CHAR(B.TXN_DATE,''dd-MON-YY'') AS SWIFT_DATE,B.AMOUNT_SOURCE AS SWIFT_AMOUNT,B.CURRENCY_CODE_2 AS SWIFT_CURRENCY ,B.AC_NUM1 AS SWIFT_ACC_NO,B.TXN_IDENTIFIER AS SWIFT_DR_CR,B.REFNUM_2 AS SWIFT_OWN_REF,B.REFNUM_3 AS SWIFT_TXN_REF

        //                LERGER_UNIQUE_ID = GvRow.Cells[2].Text.Replace("&nbsp;", "");
        //                LERGER_OWN_REF = GvRow.Cells[8].Text.Replace("&nbsp;", "");
        //                LERGER_TXN_REF = GvRow.Cells[9].Text.Replace("&nbsp;", "");
        //                LERGER_SEQ_NUM = GvRow.Cells[10].Text.Replace("&nbsp;", "");
        //                SWIFT_UNIQUE_ID = GvRow.Cells[11].Text.Replace("&nbsp;", "");
        //                SWIFT_OWN_REF = GvRow.Cells[17].Text.Replace("&nbsp;", "");
        //                SWIFT_TXN_REF = GvRow.Cells[18].Text.Replace("&nbsp;", "");
        //                SWIFT_SEQ_NUM = GvRow.Cells[19].Text.Replace("&nbsp;", "");
        //                objManRec.RollbackTransaction(LERGER_UNIQUE_ID, LERGER_OWN_REF, LERGER_TXN_REF, SWIFT_UNIQUE_ID, SWIFT_OWN_REF, SWIFT_TXN_REF, LERGER_SEQ_NUM, SWIFT_SEQ_NUM, out Msg);
        //                if (Msg != string.Empty)
        //                    AlertMsg = AlertMsg + Msg;
        //            }
        //        }
        //    }
        //    else if ((ddlTransactionType.SelectedValue == "1" && ddlnostroTransactionType.SelectedValue == "6") || (ddlTransactionType.SelectedValue == "1" && ddlnostroTransactionType.SelectedValue == "9"))
        //    {
        //        foreach (GridViewRow GvRow in gvTxn.Rows)
        //        {
        //            if (((System.Web.UI.WebControls.CheckBox)GvRow.FindControl("chkSelect")).Checked)
        //            {
        //                if (ddlTxnSearchFrm.SelectedValue == "E2")
        //                {
        //                    LERGER_UNIQUE_ID = GvRow.Cells[2].Text.Replace("&nbsp;", "");
        //                    LERGER_OWN_REF = GvRow.Cells[8].Text.Replace("&nbsp;", "");
        //                    LERGER_TXN_REF = GvRow.Cells[9].Text.Replace("&nbsp;", "");
        //                    LERGER_SEQ_NUM = GvRow.Cells[10].Text.Replace("&nbsp;", "");
        //                    SWIFT_UNIQUE_ID = "";
        //                    SWIFT_OWN_REF = "";
        //                    SWIFT_TXN_REF = "";
        //                    SWIFT_SEQ_NUM = "";
        //                    objManRec.RollbackTransaction(LERGER_UNIQUE_ID, LERGER_OWN_REF, LERGER_TXN_REF, SWIFT_UNIQUE_ID, SWIFT_OWN_REF, SWIFT_TXN_REF, LERGER_SEQ_NUM, SWIFT_SEQ_NUM, out Msg);
        //                    if (Msg != string.Empty)
        //                        AlertMsg = AlertMsg + Msg;
        //                }
        //                if (ddlTxnSearchFrm.SelectedValue == "E16")
        //                {
        //                    LERGER_UNIQUE_ID = "";
        //                    LERGER_OWN_REF = "";
        //                    LERGER_TXN_REF = "";
        //                    LERGER_SEQ_NUM = "";
        //                    SWIFT_UNIQUE_ID = GvRow.Cells[2].Text.Replace("&nbsp;", "");
        //                    SWIFT_OWN_REF = GvRow.Cells[8].Text.Replace("&nbsp;", "");
        //                    SWIFT_TXN_REF = GvRow.Cells[9].Text.Replace("&nbsp;", "");
        //                    SWIFT_SEQ_NUM = GvRow.Cells[10].Text.Replace("&nbsp;", "");
        //                    objManRec.RollbackTransaction(LERGER_UNIQUE_ID, LERGER_OWN_REF, LERGER_TXN_REF, SWIFT_UNIQUE_ID, SWIFT_OWN_REF, SWIFT_TXN_REF, LERGER_SEQ_NUM, SWIFT_SEQ_NUM, out Msg);
        //                    if (Msg != string.Empty)
        //                        AlertMsg = AlertMsg + Msg;
        //                }
        //            }
        //        }
        //    }
        //    if (AlertMsg != "")
        //        ShowMsg(AlertMsg);
        //    Filter(1);
        //}
        private void Manipulate(string Type)
        {
            try
            {
                if (Type == "1" || Type == "2")
                {
                    string Msg = string.Empty;
                    foreach (GridViewRow GvRow in gvTxn.Rows)
                    {
                        if (((System.Web.UI.WebControls.CheckBox)GvRow.FindControl("chkSelect")).Checked)
                        {
                            AlertMsg = "";
                            if (GvRow.Cells[6].Text.Replace("&nbsp;", "") != GvRow.Cells[14].Text.Replace("&nbsp;", ""))
                            {
                                AlertMsg = "Account Number is not same";
                                AlertMsg = AlertMsg.Replace("\n", "");
                            }
                            if (GvRow.Cells[7].Text.Replace("&nbsp;", "").Substring(0, 1) == GvRow.Cells[15].Text.Replace("&nbsp;", "").Substring(0, 1))
                            {
                                AlertMsg = AlertMsg + "DR_CR is same";
                                AlertMsg = AlertMsg.Replace("\n", "");

                            }
                            if (GvRow.Cells[5].Text.Replace("&nbsp;", "") != GvRow.Cells[13].Text.Replace("&nbsp;", ""))
                            {
                                AlertMsg = AlertMsg + "Currency is not same";
                                AlertMsg = AlertMsg.Replace("\n", "");
                            }
                            if (AlertMsg == "")
                            {
                                LERGER_UNIQUE_ID = GvRow.Cells[2].Text.Replace("&nbsp;", "");
                                LERGER_OWN_REF = GvRow.Cells[8].Text.Replace("&nbsp;", "");
                                LERGER_TXN_REF = GvRow.Cells[9].Text.Replace("&nbsp;", "");
                                SWIFT_UNIQUE_ID = GvRow.Cells[10].Text.Replace("&nbsp;", "");
                                SWIFT_OWN_REF = GvRow.Cells[16].Text.Replace("&nbsp;", "");
                                SWIFT_TXN_REF = GvRow.Cells[17].Text.Replace("&nbsp;", "");

                                //objManRec.ManipulateTransaction(Type, ddlTxnSearchFrm.SelectedValue, "", LERGER_UNIQUE_ID, LERGER_OWN_REF, LERGER_TXN_REF, "", SWIFT_UNIQUE_ID, SWIFT_OWN_REF, SWIFT_TXN_REF, out Msg);
                                objManRec.ManipulateTransaction(Type, "", "", LERGER_UNIQUE_ID, LERGER_OWN_REF, LERGER_TXN_REF, "", SWIFT_UNIQUE_ID, SWIFT_OWN_REF, SWIFT_TXN_REF, out Msg);
                                if (Msg != string.Empty)
                                    AlertMsg = AlertMsg + Msg;
                            }
                            else
                            {
                                if (AlertMsg != "")
                                    ShowMsg(AlertMsg);
                            }
                        }
                    }
                    if (AlertMsg != "")
                        ShowMsg(AlertMsg);

                    Filter(1);
                }
                //if (Type =="4")
                //{
                //    string Msg = string.Empty;
                //    string seqnum, Accno, DR_CR, Currency;
                //    DataTable dt = new DataTable();
                //    foreach (GridViewRow GvRow in gvTxn.Rows)
                //    {
                //        if (((System.Web.UI.WebControls.CheckBox)GvRow.FindControl("chkSelect")).Checked)
                //        {
                //            //A.TXN_UNIQUE_ID AS LERGER_UNIQUE_ID,TO_CHAR(A.TXN_DATE,''dd-MON-YY'') AS LERGER_DATE,A.AMOUNT_SOURCE AS LERGER_AMOUNT,A.CURRENCY_CODE_2 AS LERGER_CURRENCY,A.AC_NUM1 AS LERGER_ACC_NO,A.TXN_IDENTIFIER AS LERGER_DR_CR,A.REFNUM_2 AS LERGER_OWN_REF,A.REFNUM_3 AS LERGER_TXN_REF,
                //            //B.TXN_UNIQUE_ID AS SWIFT_UNIQUE_ID,TO_CHAR(B.TXN_DATE,''dd-MON-YY'') AS SWIFT_DATE,B.AMOUNT_SOURCE AS SWIFT_AMOUNT,B.CURRENCY_CODE_2 AS SWIFT_CURRENCY ,B.AC_NUM1 AS SWIFT_ACC_NO,B.TXN_IDENTIFIER AS SWIFT_DR_CR,B.REFNUM_2 AS SWIFT_OWN_REF,B.REFNUM_3 AS SWIFT_TXN_REF
                //            //LERGER_SEQ_NUM, SWIFT_SEQ_NUM

                //            if (ddlTxnSearchFrm.SelectedValue == "E2")
                //            {
                //                AlertMsg = "";
                //                System.Web.UI.WebControls.TextBox txt = (System.Web.UI.WebControls.TextBox)GvRow.Cells[1].FindControl("Txtseqno");
                //                LERGER_SEQ_NUM = txt.Text;//This will be desired one
                //                LERGER_UNIQUE_ID = GvRow.Cells[2].Text.Replace("&nbsp;", "");
                //                LERGER_OWN_REF = GvRow.Cells[8].Text.Replace("&nbsp;", "");
                //                LERGER_TXN_REF = GvRow.Cells[9].Text.Replace("&nbsp;", "");
                //                SWIFT_SEQ_NUM = "";
                //                SWIFT_UNIQUE_ID = "";
                //                SWIFT_OWN_REF = "" ;
                //                SWIFT_TXN_REF = "";
                //                if (LERGER_SEQ_NUM != "")
                //                {
                //                    if (ddlTxnSearchFrm.SelectedValue == "E2")
                //                    {
                //                        searchfrom = "E16";
                //                    }
                //                    else if (ddlTxnSearchFrm.SelectedValue == "E16")
                //                    {
                //                        searchfrom = "E2";
                //                    }
                //                    dt = objManRec.Bindseqnumdetails(HttpContext.Current.Session["FinID"].ToString(), searchfrom, LERGER_SEQ_NUM);
                //                    if (dt.Rows.Count > 0)
                //                    {
                //                        Accno = dt.Rows[0]["AC_NUM1"].ToString();
                //                        DR_CR = dt.Rows[0]["TXN_IDENTIFIER"].ToString();
                //                        Currency = dt.Rows[0]["CURRENCY_CODE_2"].ToString();
                //                        if (Currency != GvRow.Cells[5].Text.Replace("&nbsp;", ""))
                //                        {
                //                            AlertMsg = "Currency is not same,";
                //                            AlertMsg = AlertMsg.Replace("\n", "");
                //                        }
                //                        if (Accno != GvRow.Cells[6].Text.Replace("&nbsp;", ""))
                //                        {
                //                            AlertMsg = AlertMsg + "Account Number is not same,";
                //                            AlertMsg = AlertMsg.Replace("\n", "");
                //                        }
                //                        if (DR_CR.Substring(0, 1) == GvRow.Cells[7].Text.Replace("&nbsp;", "").Substring(0, 1))
                //                        {
                //                            AlertMsg = AlertMsg + "DR_CR is same";
                //                            AlertMsg = AlertMsg.Replace("\n", "");
                //                        }
                //                    }
                //                }
                //                if (AlertMsg == "")
                //                {
                //                    objManRec.ManipulateTransaction(Type, ddlTxnSearchFrm.SelectedValue, LERGER_SEQ_NUM, LERGER_UNIQUE_ID, LERGER_OWN_REF, LERGER_TXN_REF, SWIFT_SEQ_NUM, SWIFT_UNIQUE_ID, SWIFT_OWN_REF, SWIFT_TXN_REF, out Msg);
                //                    if (Msg != string.Empty)
                //                        AlertMsg = AlertMsg + Msg;
                //                }
                //                else
                //                {
                //                    if (AlertMsg != "")
                //                        ShowMsg(AlertMsg);
                //                }
                //            }
                //            if (ddlTxnSearchFrm.SelectedValue == "E16")
                //            {
                //                AlertMsg = "";
                //                LERGER_SEQ_NUM = "";
                //                LERGER_UNIQUE_ID = "";
                //                LERGER_OWN_REF = "";
                //                LERGER_TXN_REF = "";
                //                System.Web.UI.WebControls.TextBox txt = (System.Web.UI.WebControls.TextBox)GvRow.Cells[1].FindControl("Txtseqno");
                //                SWIFT_SEQ_NUM = txt.Text;//This will be desired one
                //                SWIFT_UNIQUE_ID = GvRow.Cells[2].Text.Replace("&nbsp;", "");
                //                SWIFT_OWN_REF = GvRow.Cells[8].Text.Replace("&nbsp;", "");
                //                SWIFT_TXN_REF = GvRow.Cells[9].Text.Replace("&nbsp;", "");
                //                if (SWIFT_SEQ_NUM != "")
                //                {
                //                    if (ddlTxnSearchFrm.SelectedValue == "E2")
                //                    {
                //                        searchfrom = "E16";
                //                    }
                //                    else if (ddlTxnSearchFrm.SelectedValue == "E16")
                //                    {
                //                        searchfrom = "E2";
                //                    }
                //                    dt = objManRec.Bindseqnumdetails(HttpContext.Current.Session["FinID"].ToString(), searchfrom, SWIFT_SEQ_NUM);
                //                    if (dt.Rows.Count > 0)
                //                    {
                //                        Accno = dt.Rows[0]["AC_NUM1"].ToString();
                //                        DR_CR = dt.Rows[0]["TXN_IDENTIFIER"].ToString();
                //                        Currency = dt.Rows[0]["CURRENCY_CODE_2"].ToString();
                //                        if (Currency != GvRow.Cells[5].Text.Replace("&nbsp;", ""))
                //                        {
                //                            AlertMsg = "Currency is not same,";
                //                            AlertMsg = AlertMsg.Replace("\n", "");
                //                        }
                //                        if (Accno != GvRow.Cells[6].Text.Replace("&nbsp;", ""))
                //                        {
                //                            AlertMsg = AlertMsg + "Account Number is not same,";
                //                            AlertMsg = AlertMsg.Replace("\n", "");
                //                        }
                //                        if (DR_CR.Substring(0, 1) == GvRow.Cells[7].Text.Replace("&nbsp;", "").Substring(0, 1))
                //                        {
                //                            AlertMsg = AlertMsg + "DR_CR is same";
                //                            AlertMsg = AlertMsg.Replace("\n", "");
                //                        }
                //                    }
                //                }
                //                if (AlertMsg == "")
                //                {
                //                    objManRec.ManipulateTransaction(Type, ddlTxnSearchFrm.SelectedValue, LERGER_SEQ_NUM, LERGER_UNIQUE_ID, LERGER_OWN_REF, LERGER_TXN_REF, SWIFT_SEQ_NUM, SWIFT_UNIQUE_ID, SWIFT_OWN_REF, SWIFT_TXN_REF, out Msg);
                //                    if (Msg != string.Empty)
                //                        AlertMsg = AlertMsg + Msg;
                //                }
                //                else
                //                {
                //                    if (AlertMsg != "")
                //                        ShowMsg(AlertMsg);
                //                }
                //            }
                //        }
                //    }
                //    if (AlertMsg != "")
                //        ShowMsg(AlertMsg);



                //    Filter(1);
                //}
            }
            catch (Exception Ex) { ShowMsg(Ex.Message); }
        }
        private void ManipulateBR(string Type, string stmtUnique, string ledgerUnique, string stmtEntity, string ledgerEntity, string stmtremark, string ledgerremark,string bkacc,string englacc)
        {
            try
            {
                string NetworkName = string.Empty;
                string TxnIdentifier = string.Empty;
                string Device = string.Empty;
                switch (Type)
                {
                    #region ManualReconciliation
                    //ManualReconciliation
                    case "MR":
                        {

                            string Msg = string.Empty;
                            //if (RootGridValidation())
                            //{

                            //    //string Msg = string.Empty;
                            //    foreach (GridViewRow GvRow in gvTxn.Rows)
                            //    {
                            //        //if (((CheckBox)gvTxn.Rows[0].Cells[0].FindControl("chkSelect")).Checked)
                            //        //{
                            //        //    CheckBox chk = (CheckBox)gvTxn.Rows[0].Cells[0].FindControl("chkSelect");
                            //        //    chk.Checked = false;
                            //        //}

                            //        if (((CheckBox)GvRow.FindControl("chkSelect")).Checked)
                            //        {
                            //            int rowIndex = GvRow.DataItemIndex + 1;

                            //            STMTENTITY = gvTxn.Rows[rowIndex].Cells[14].Text.Replace("&nbsp;", "");
                            //            STMTSEQ = gvTxn.Rows[rowIndex].Cells[1].Text.Replace("&nbsp;", "");
                            //            STMTSEQ_VAR += gvTxn.Rows[rowIndex].Cells[1].Text + ",";

                            //            STMTSEQ_VAR.TrimEnd(',');
                            //            if (Msg != string.Empty)
                            //                AlertMsg = AlertMsg + Msg;
                            //        }
                            //    }

                            //    if (AlertMsg != "")
                            //        ShowMsg(AlertMsg);
                            //}
                            //if (RootGridValidation2())
                            //{
                            //    //if (((CheckBox)row.Cells[0].FindControl("chkSelect")).Checked)
                            //    //{
                            //    //    CheckBox chk = (CheckBox)row.Cells[0].FindControl("chkSelect");
                            //    //    chk.Checked = false;
                            //    //}

                            //    foreach (GridViewRow GvRow1 in GridView1.Rows)
                            //    {
                            //        if (((CheckBox)GvRow1.FindControl("GridView1chkSelect")).Checked)
                            //        {
                            //            int rowIndex = GvRow1.DataItemIndex + 1;
                            //            ENENTITY = GridView1.Rows[rowIndex].Cells[14].Text.Replace("&nbsp;", "");
                            //            ENSEQ = GridView1.Rows[rowIndex].Cells[1].Text.Replace("&nbsp;", "");
                            //            ENSEQ_VAR += GridView1.Rows[rowIndex].Cells[1].Text + ",";

                            //            if (Msg != string.Empty)
                            //                AlertMsg = AlertMsg + Msg;
                            //        }
                            //    }

                            //    if (AlertMsg != "")
                            //        ShowMsg(AlertMsg);
                            //}

                            STMTENTITY = stmtEntity;
                            STMTSEQ_VAR = stmtUnique;
                            ENENTITY = ledgerEntity;
                            ENSEQ_VAR = ledgerUnique;

                            if (STMTENTITY != "" && STMTSEQ_VAR != "" && ENENTITY != "" && ENSEQ_VAR != "")
                            {
                                if (ddlTransactionNature.SelectedValue == "1")
                                {
                                    STMTSEQ_VAR = STMTSEQ_VAR.TrimEnd(',');
                                    //ENSEQ_VAR = ENSEQ_VAR.TrimEnd(',');
                                    objManRec.BRManipulateTransaction(STMTENTITY, STMTSEQ_VAR, "1", "1", txtRemarks.Text.ToString().Trim(), ddlTransactionNature.SelectedValue, ddlManualrecontype.SelectedValue, stmtremark, ledgerremark,bkacc,englacc, out Msg);
                                }
                                else
                                {
                                    STMTSEQ_VAR = STMTSEQ_VAR.TrimEnd(',');
                                    ENSEQ_VAR = ENSEQ_VAR.TrimEnd(',');
                                    objManRec.BRManipulateTransaction(STMTENTITY, STMTSEQ_VAR, ENENTITY, ENSEQ_VAR, txtRemarks.Text.ToString().Trim(), ddlTransactionNature.SelectedValue, ddlManualrecontype.SelectedValue, stmtremark, ledgerremark,bkacc,englacc, out Msg);
                                }
                            }
                            else if (STMTENTITY != "" && STMTSEQ_VAR != "")
                            {
                                STMTSEQ_VAR = STMTSEQ_VAR.TrimEnd(',');
                                ENSEQ_VAR = ENSEQ_VAR.TrimEnd(',');
                                objManRec.BRManipulateTransaction(STMTENTITY, STMTSEQ_VAR, "1", "1", txtRemarks.Text.ToString().Trim(), ddlTransactionNature.SelectedValue, ddlManualrecontype.SelectedValue, stmtremark, ledgerremark,bkacc,englacc, out Msg);
                            }

                            else if (ENENTITY != "" && ENSEQ_VAR != "")
                            {
                                STMTSEQ_VAR = STMTSEQ_VAR.TrimEnd(',');
                                ENSEQ_VAR = ENSEQ_VAR.TrimEnd(',');
                                objManRec.BRManipulateTransaction("1", "1", ENENTITY, ENSEQ_VAR, txtRemarks.Text.ToString().Trim(), ddlTransactionNature.SelectedValue, ddlManualrecontype.SelectedValue, stmtremark, ledgerremark,bkacc,englacc, out Msg);
                           

                            }
                        }
                        break;
                    #endregion
                }
                Filter(1);
                gvTxnbind();
                gridview1bind();
            }
            catch (Exception Ex) { ShowMsg(Ex.Message); }
        }
        //private void AmountdiffTransaction()
        //{
        //    if (ddlrecontype.SelectedValue == "2")
        //    {
        //        string Msg = string.Empty;
        //        foreach (GridViewRow GvRow in gvTxn.Rows)
        //        {
        //            if (((System.Web.UI.WebControls.CheckBox)GvRow.FindControl("chkSelect")).Checked)
        //            {
        //                //A.TXN_UNIQUE_ID AS LERGER_UNIQUE_ID,TO_CHAR(A.TXN_DATE,''dd-MON-YY'') AS LERGER_DATE,A.AMOUNT_SOURCE AS LERGER_AMOUNT,A.CURRENCY_CODE_2 AS LERGER_CURRENCY,A.AC_NUM1 AS LERGER_ACC_NO,A.TXN_IDENTIFIER AS LERGER_DR_CR,A.REFNUM_2 AS LERGER_OWN_REF,A.REFNUM_3 AS LERGER_TXN_REF,
        //                //B.TXN_UNIQUE_ID AS SWIFT_UNIQUE_ID,TO_CHAR(B.TXN_DATE,''dd-MON-YY'') AS SWIFT_DATE,B.AMOUNT_SOURCE AS SWIFT_AMOUNT,B.CURRENCY_CODE_2 AS SWIFT_CURRENCY ,B.AC_NUM1 AS SWIFT_ACC_NO,B.TXN_IDENTIFIER AS SWIFT_DR_CR,B.REFNUM_2 AS SWIFT_OWN_REF,B.REFNUM_3 AS SWIFT_TXN_REF
        //                decimal LERGER_AMOUNT, Swift_AMOUNT;
        //                LERGER_UNIQUE_ID = GvRow.Cells[2].Text.Replace("&nbsp;", "");
        //                LERGER_OWN_REF = GvRow.Cells[8].Text.Replace("&nbsp;", "");
        //                LERGER_TXN_REF = GvRow.Cells[9].Text.Replace("&nbsp;", "");
        //                LERGER_SEQ_NUM = GvRow.Cells[10].Text.Replace("&nbsp;", "");
        //                SWIFT_UNIQUE_ID = GvRow.Cells[11].Text.Replace("&nbsp;", "");
        //                SWIFT_OWN_REF = GvRow.Cells[17].Text.Replace("&nbsp;", "");
        //                SWIFT_TXN_REF = GvRow.Cells[18].Text.Replace("&nbsp;", "");
        //                SWIFT_SEQ_NUM = GvRow.Cells[19].Text.Replace("&nbsp;", "");
        //                LERGER_AMOUNT = Convert.ToDecimal(GvRow.Cells[4].Text.Replace("&nbsp;", ""));
        //                Swift_AMOUNT = Convert.ToDecimal(GvRow.Cells[13].Text.Replace("&nbsp;", ""));
        //                Diff_amount = GvRow.Cells[20].Text.Replace("&nbsp;", "");
        //                if (Swift_AMOUNT > LERGER_AMOUNT)
        //                {
        //                    Entity = "E16";
        //                }
        //                else if (Swift_AMOUNT < LERGER_AMOUNT)
        //                {
        //                    Entity = "E2";
        //                }
        //                DataTable dtData = objManRec.checkamountdiff(Entity, LERGER_UNIQUE_ID, SWIFT_UNIQUE_ID);
        //               // if (dtData.Rows[0]["PROCESS_CODE"].ToString() == "")
        //              //  {
        //                    objManRec.AmtdiffTransaction(Entity, LERGER_UNIQUE_ID, LERGER_OWN_REF, LERGER_TXN_REF, SWIFT_UNIQUE_ID, SWIFT_OWN_REF, SWIFT_TXN_REF, LERGER_SEQ_NUM, SWIFT_SEQ_NUM, Diff_amount, out Msg);
        //               // }
        //              //  else
        //              //  {
        //              //      AlertMsg = "Already Amount Difference Done.";
        //               // }
        //                if (Msg != string.Empty)
        //                    AlertMsg = AlertMsg + Msg;
        //            }
        //        }
        //        if (AlertMsg != "")
        //            ShowMsg(AlertMsg);
        //        Filter(1);
        //    }
        //    //if (ddlrecontype.SelectedValue == "1")
        //    //{
        //    //    if (ddlnostroTransactionType.SelectedValue == "8")
        //    //    {

        //    //        string Msg = string.Empty;
        //    //        foreach (GridViewRow GvRow in gvTxn.Rows)
        //    //        {
        //    //            if (((System.Web.UI.WebControls.CheckBox)GvRow.FindControl("chkSelect")).Checked)
        //    //            {
        //    //                LERGER_UNIQUE_ID = GvRow.Cells[2].Text.Replace("&nbsp;", "");
        //    //                LERGER_OWN_REF = GvRow.Cells[8].Text.Replace("&nbsp;", "");
        //    //                LERGER_TXN_REF = GvRow.Cells[9].Text.Replace("&nbsp;", "");
        //    //                LERGER_SEQ_NUM = GvRow.Cells[10].Text.Replace("&nbsp;", "");
        //    //                objManRec.SameentityAmtdiffTransaction(ddlTxnSearchFrm.SelectedValue, LERGER_UNIQUE_ID, LERGER_OWN_REF, LERGER_TXN_REF, LERGER_SEQ_NUM, txtupdateamount.Text, txtdiffamount.Text, out Msg);
        //    //            }
        //    //        }
        //    //        if (Msg != string.Empty)
        //    //            AlertMsg = AlertMsg + Msg;
        //    //    }
        //    //    if (AlertMsg != "")
        //    //        ShowMsg(AlertMsg);
        //    //    Filter(1);
        //    //}
        //}
        //private DataTable FilterExport(int PageIndex)
        //{
        //    objManRec.TxnFromDate = txtStartTxnDate.Text.Trim();
        //    objManRec.TxnToDate = txtEndTxnDate.Text.Trim();

        //    //  objManRec.TxnType = ddlTransactionType.SelectedValue.Trim();
        //    //  objManRec.NetworkName = ddlNetworkName.SelectedItem.Text.Trim();
        //    //objManRec.TxnNature = ddlTransactionNature.SelectedValue.Trim();
        //    // objManRec.TxnSearchFrom = ddlTxnSearchFrm.SelectedValue.Trim();
        //    //objManRec.TxnSearchFrmName = ddlTxnSearchFrm.SelectedItem.Text.Trim();
        //    //objManRec.TxnType = ddltranstype.SelectedItem.Value.Trim();
        //    //objManRec.FromAmtRange = txtAmtFromrng.Text.Trim();
        //    //objManRec.ToAmtRange = txtAmtTorng.Text.Trim();

        //    // objManRec.TxnNostroType = ddlnostroTransactionType.SelectedValue.Trim();
        //    //if (ddlaccno.SelectedValue == "0" && !string.IsNullOrEmpty(HttpContext.Current.Session["NostroAcct"].ToString()))
        //    //{
        //    //    objManRec.NOstroACC = HttpContext.Current.Session["NostroAcct"].ToString().Replace(",", "','");
        //    //}
        //    //else
        //    //{
        //    //    objManRec.NOstroACC = ddlaccno.SelectedValue.Trim();
        //    //}

        //    if (objManRec.TxnType == "1")
        //        objManRec.TxnType = "1";
        //    else if (objManRec.TxnType == "2")
        //        objManRec.TxnType = "2";
        //    else
        //        objManRec.TxnType = "";
        //    //Filter Various Numbers
        //    //if (ddlOrderby.SelectedItem.Value == "--Select--")
        //    //    objManRec.Orderby = "UNIQUE_ID ASC";
        //    //else
        //    //    objManRec.Orderby = ddlOrderby.SelectedItem.Value;

        //    //if (objManRec.TxnSearchFrmName == "LEDGER")
        //    //    objManRec.TxnSearchFrmName = "E2";
        //    //else if (objManRec.TxnSearchFrmName == "STATEMENT")
        //    //    objManRec.TxnSearchFrmName = "E13";
        //    //else
        //    //    objManRec.TxnSearchFrmName = "BOTH";
        //    for (int i = 0; i < gvFilterNos.Rows.Count; i++)
        //    {
        //        GridViewRow grFilterRow = gvFilterNos.Rows[i];
        //        System.Web.UI.WebControls.TextBox FieldVal = (System.Web.UI.WebControls.TextBox)grFilterRow.Cells[1].FindControl("txtFieldValue");
        //        if (FieldVal.Text.Trim() != "")
        //        {
        //            if (objManRec.Nos != "")
        //                objManRec.Nos = objManRec.Nos + "|" + grFilterRow.Cells[0].Text.Replace("&nbsp;", "") + "~" + FieldVal.Text.Trim();
        //            else
        //                objManRec.Nos = grFilterRow.Cells[0].Text.Replace("&nbsp;", "") + "~" + FieldVal.Text.Trim();
        //        }
        //    }
        //    //Txn Present or Absent
        //    objManRec.TxnPresentAbsent = string.Empty;
        //    for (int i = 0; i < gvTxnPresentAbsent.Rows.Count; i++)
        //    {
        //        GridViewRow grFilterRow = gvTxnPresentAbsent.Rows[i];
        //        DropDownList ddlVal = (DropDownList)grFilterRow.Cells[2].FindControl("ddlTxnPresentAbsent");
        //        if (ddlVal.SelectedValue != "0")
        //        {
        //            if (grFilterRow.Cells[1].Text == "NOSTRO")
        //            {
        //                grFilterRow.Cells[1].Text = "MEMBER";
        //            }
        //            if (objManRec.TxnPresentAbsent != "")
        //                objManRec.TxnPresentAbsent = objManRec.TxnPresentAbsent + "|" + grFilterRow.Cells[1].Text.Replace("&nbsp;", "") + "~" + ddlVal.SelectedValue.Trim();
        //            else
        //                objManRec.TxnPresentAbsent = grFilterRow.Cells[1].Text.Replace("&nbsp;", "") + "~" + ddlVal.SelectedValue.Trim();

        //            if (grFilterRow.Cells[1].Text == "MEMBER")
        //            {
        //                grFilterRow.Cells[1].Text = "NOSTRO";
        //            }
        //        }
        //    }
        //    DataTable dt = objManRec.BindTxnRootGrid(HttpContext.Current.Session["FinId"].ToString(), ddlBankType.SelectedItem.Value, PageIndex, Convert.ToInt32(ddlPageSize.SelectedValue), out RecCnt, Session["Mode"].ToString());
        //    // lblcount.Text = RecCnt.ToString();
        //    //spanTxnStatus.InnerText = string.Empty;
        //    //if (ddlTransactionType.SelectedValue == "1" && ddlnostroTransactionType.SelectedValue != "5")
        //    //{
        //    //    btnMatchTxn.Visible = false;
        //    //    BtnRollback.Visible = true;
        //    //    btnamtdiff.Visible = false;
        //    //}
        //    //else if (ddlTransactionType.SelectedValue == "1" && ddlnostroTransactionType.SelectedValue == "5")
        //    //{
        //    //    btnMatchTxn.Visible = false;
        //    //    BtnRollback.Visible = false;
        //    //    btnamtdiff.Visible = true;
        //    //}
        //    //else if (ddlTransactionType.SelectedValue == "2")
        //    //{
        //    //    btnMatchTxn.Visible = true;
        //    //    BtnRollback.Visible = false;
        //    //    btnamtdiff.Visible = false;
        //    //}
        //    return dt;
        //    //BindChildGrid(string.Empty, string.Empty, string.Empty, string.Empty);
        //}
        //protected void Btnexport_Click(object sender, EventArgs e)
        //{
        //    char quates = '\'';
        //    Response.ClearContent();
        //    Response.Buffer = true;
        //    DataTable dt = new DataTable();
        //    //Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + ddlaccno.SelectedItem.Text+".xls" + "\""));
        //    Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"Export.xls" + "\""));
        //    Response.ContentType = "application/ms-excel";
        //    dt = FilterExport(1);
        //    string str = string.Empty;
        //    foreach (DataColumn dtcol in dt.Columns)
        //    {
        //        Response.Write(str + dtcol.ColumnName);
        //        str = "\t";
        //    }
        //    Response.Write("\n");
        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        str = "";
        //        for (int j = 0; j < dt.Columns.Count; j++)
        //        {
        //            Response.Write(str + quates.ToString().Trim() + Convert.ToString(dr[j]));
        //            str = "\t";
        //        }
        //        Response.Write("\n");
        //    }
        //    Response.End();
        //}

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            try
            {
                objManRec.Write("btnExport_Click event is clicked");

                if (Session["Mode"].ToString() == "C")
                {
                    if (ddlDownloadRpt.SelectedIndex == 0)
                    {

                    }
                    else if (ddlDownloadRpt.SelectedIndex == 1)
                    {
                        //statement
                        string ReportName = "Statement";
                        GridView gridName = this.gvTxn;
                        ExportExcel(ReportName, gridName);

                    }
                    else if (ddlDownloadRpt.SelectedIndex == 2)
                    {
                        //gl or encollect
                        string ReportName = "Encolect_or_GL";
                        GridView gridName = this.GridView1;
                        ExportExcel(ReportName, gridName);

                    }
                }

                if (Session["Mode"].ToString() == "M")
                {
                    if (ddlDownloadRpt.SelectedIndex == 0)
                    {

                    }
                    else if (ddlDownloadRpt.SelectedIndex == 1)
                    {
                        //statement
                        string ReportName = "Statement";
                        GridView gridName = this.gvTxn;
                        ExportExcel(ReportName, gridName);
                    }
                    else if (ddlDownloadRpt.SelectedIndex == 2)
                    {
                        //gl or encollect
                        string ReportName = "Encolect_or_GL";
                        GridView gridName = this.GridView1;
                        ExportExcel(ReportName, gridName);

                    }
                }

                if (Session["Mode"].ToString() == "D")
                {
                    if (ddlDownloadRpt.SelectedIndex == 0)
                    {
                    }
                    else if (ddlDownloadRpt.SelectedIndex == 1)
                    {
                        //statement                     
                        string ReportName = "Statement";
                        GridView gridName = this.gvTxn;
                        ExportExcel(ReportName, gridName);
                    }
                    else if (ddlDownloadRpt.SelectedIndex == 2)
                    {
                        //gl or encollect                      
                        string ReportName = "Encolect_or_GL";
                        GridView gridName = this.GridView1;
                        ExportExcel(ReportName, gridName);
                    }

                }
            }
            catch (Exception ex)
            {
                objManRec.Write("Exception in BR Manual Pending excel Download: " + ex.Message.ToString());
            }

        }

        private void ExportExcel(string ReportName, GridView gridName)
        {
            try
            {
                DataTable dt1 = GetDgvToTable(gridName);
                dt1 = dt1.Rows.Cast<DataRow>().Where(r => string.Join("", r.ItemArray).Trim() != string.Empty).CopyToDataTable();
                dt1.Columns.RemoveAt(0);
                dt1.Columns.RemoveAt(16);
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt1, ReportName);
                    string ReportFileName = ReportName + ".xlsx";
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=" + ReportFileName);
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
            catch (Exception ex)
            {
                objManRec.Write("Exception in BR Manual Pending excel Download : " + ex.Message.ToString());
            }
            finally
            {
                Response.End();
            }

        }
        public DataTable GetDgvToTable(GridView dgv)
        {
            DataTable dt = new DataTable();

            //Column
            for (int count = 0; count < dgv.Columns.Count; count++)
            {
                DataColumn dc = new DataColumn(dgv.Columns[count].ToString());
                dt.Columns.Add(dc);
            }

            //Row
            for (int count = 0; count < dgv.Rows.Count; count++)
            {
                DataRow dr = dt.NewRow();
                for (int countsub = 0; countsub < dgv.Columns.Count; countsub++)
                {
                    dr[countsub] = Convert.ToString(dgv.Rows[count].Cells[countsub].Text.Replace("&nbsp;", ""));
                }
                dt.Rows.Add(dr);
            }

            return dt;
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
                              select (string)gvTxn.Rows[msgRow.RowIndex].Cells[14].Text.Replace("&nbsp;", "");
            if (checkedRows.Count() > 0)
                return true;
            else
            {
                ShowMsg("Select Transaction to process");
                return false;
            }
        }
        private bool RootGridValidation2()
        {
            if (GridView1.Rows.Count == 0)
            {
                //ShowMsg("No Records Available");
                return false;
            }
            //GridViewRow GvRow=gvTxn;
            var checkedRows = from GridViewRow msgRow in GridView1.Rows
                              where ((CheckBox)msgRow.FindControl("GridView1chkSelect")).Checked
                              select (string)GridView1.Rows[msgRow.RowIndex].Cells[14].Text.Replace("&nbsp;", "");
            if (checkedRows.Count() > 0)
                return true;
            else
            {
                ShowMsg("Select Transaction to process");
                return false;
            }
        }
        private void ManualEntryTranscation()
        {
            // div2.Visible = false;
            string Msg = string.Empty;

            //objManRec.ManualEntry(ddlTxnSearchFrm.SelectedValue, txtaccno.Text, txtvaluedate.Text, txtEntrydate.Text, txtcurrencycode.Text, TxtAmount.Text, Txtdrcr.Text, Txtownref.Text, Txttxnref.Text, txtsupliyinfo.Text, txtopeningbal.Text, txtclosiingbal.Text,txttxntype.Text, out Msg);
            if (Msg != string.Empty)
                AlertMsg = AlertMsg + Msg;
            if (AlertMsg != "")
                ShowMsg(AlertMsg);
            Filter(1);
        }
        protected void btnSAmtDIFF_Click(object sender, EventArgs e)
        {

            //  AmountdiffTransaction();
        }
    }
}