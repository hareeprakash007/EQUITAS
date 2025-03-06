using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Web;
using Recon_Reports;
using Microsoft.Reporting.WebForms;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using iTextSharp.text.pdf;
using System.Text;
using System.Reflection;
using System.Runtime.InteropServices;
using Excell = Microsoft.Office.Interop.Excel;
using System.Globalization;
using System.Threading;
using ClosedXML.Excel;
using StarRECON.App_Class;
using System.Net;
using System.Web.Services;
using System.Web.Script.Services;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace StarRecon
{
    public partial class ReportFields : System.Web.UI.Page
    {
        Recon_Reports.Reports objRpt = new Recon_Reports.Reports();
        string PageName = "Reports Page";

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["UserName"] == null)
                {
                    Session.Abandon();
                    Response.Redirect("Default.aspx");
                    return;
                }
                if (!IsPostBack)
                {
                    // objRpt.Write("Reports page page loading Starting");
                    FetchLoadPageDetails();
                    rblRptViewer.Checked = false;
                    rblRptExport.Checked = true;
                    btnExport.Visible = true;
                    btnFilter.Visible = false;
                    ddlRptExport.Enabled = true;
                    //ddlRptExport.Items.Clear();
                    //ddlRptExport.Items.Add(new ListItem("--SELECT--", ""));
                    ddlRptExport.Items.Add(new ListItem("EXCEL", "EXCEL"));
                    ddlRptExport.Items.Add(new ListItem("PDF", "PDF"));
                    ddlRptExport.Items.Add(new ListItem("XLS", "XLS"));
                    ddlRptExport.Items.Add(new ListItem("CSV", "CSV"));
                    ddlRptExport.Items.Add(new ListItem("MSWORD", "MSWORD"));
                    // objRpt.Write("Reports page page loading Ending");
                }

            }
            catch (Exception ex)
            {
                objRpt.Write("ReportFields page load exception Report Viewer : " + ex.Message.ToString());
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

        protected void ddlFinId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFinId.SelectedIndex != 0)
            {
                objRpt.BindNetwork(ddlNetworkName, ddlFinId.SelectedItem.Value, PageName);
                objRpt.BindBranch(chkBranch, ddlFinId.SelectedItem.Value, Session["UserName"].ToString(), PageName);
                objRpt.BindMerchantNameReport(chkMerchantId, ddlFinId.SelectedItem.Value, PageName);
                objRpt.BindPosId(chkPosId, ddlFinId.SelectedItem.Value, PageName);
                objRpt.BindCurrencyCode(ddlCurrencyCode, ddlFinId.SelectedItem.Value, PageName);
                gvTxnPresentAbsent.DataSource = objRpt.BindEntityMergedNetwork(ddlFinId.SelectedItem.Value, PageName);
                gvTxnPresentAbsent.DataBind();
                gvResponseCode.DataSource = objRpt.BindEntityMergedNetwork(ddlFinId.SelectedItem.Value, PageName);
                gvResponseCode.DataBind();
                gvTxnTextFiled.DataSource = objRpt.BindTextFilter(ddlFinId.SelectedItem.Value, PageName);
                gvTxnTextFiled.DataBind();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Bank...!!!')", true);
                return;
            }
        }

        protected void ddlReportFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlReportFilter.SelectedValue != String.Empty)
                {
                    objRpt.Write("ddlReportFilter is selected and Report ID : " + ddlReportFilter.SelectedValue);
                    clear();
                    System.Data.DataTable dt = (System.Data.DataTable)objRpt.GetControlsId(ddlReportFilter.SelectedValue);
                    if (dt.Rows.Count != 0)
                    {
                        foreach (DataRow drow in dt.Rows)
                        {

                            if (drow["CONTROL_CAPTION"].ToString() != "")
                            {
                                HtmlTableCell td = (HtmlTableCell)tblFilter.FindControl("td" + drow["PARAM_CONTROL_ID"].ToString().Substring(2));
                                td.InnerText = drow["CONTROL_CAPTION"].ToString();
                            }

                            switch (drow["PARAM_ID"].ToString())
                            {
                                case "1":
                                    txtStartSettlementDate.Enabled = true;
                                    txtEndSettlementDate.Enabled = true;
                                    break;

                                case "2":
                                    txtStartTransactionDate.Enabled = true;
                                    txtEndTransactionDate.Enabled = true;
                                    break;

                                case "3":
                                    txtTxnStartTime.Enabled = true;
                                    txtTxnEndTime.Enabled = true;
                                    break;


                                case "4":
                                    gvTxnTextFiled.Enabled = true;
                                    break;


                                case "5":
                                    ddlNetworkName.Enabled = true;
                                    break;


                                case "6":
                                    ddlTxnType.Enabled = true;
                                    break;


                                case "7":
                                    ddlTxnNature.Enabled = true;
                                    break;

                                case "8":
                                    ddlReconType.Enabled = true;

                                    break;

                                case "9":
                                    ddlDeviceType.Enabled = true;
                                    break;


                                case "10":
                                    ddlFileType.Enabled = true;
                                    break;


                                case "11":
                                    chkTerminalId.Enabled = true;
                                    break;


                                case "12":
                                    chkBranch.Enabled = true;
                                    break;


                                case "13":
                                    chkMerchantId.Enabled = true;
                                    break;

                                case "14":
                                    chkPosId.Enabled = true;
                                    break;

                                case "15":
                                    ddlCurrencyCode.Enabled = true;

                                    break;

                                case "16":
                                    ddlDisputeStatus.Enabled = true;
                                    break;

                                case "17":
                                    ddlBaseentity.Enabled = true;
                                    break;

                                case "18":
                                    gvTxnPresentAbsent.Enabled = true;
                                    break;

                                case "19":
                                    gvResponseCode.Enabled = true;
                                    break;

                                case "20":
                                    ddlReasonType.Enabled = true;
                                    break;
                                case "21":
                                    ddlcardtype.Enabled = true;
                                    break;
                                case "22":
                                    ddlreportgroup.Enabled = true;
                                    break;
                                case "23":
                                    ddlDomInt.Enabled = true;
                                    break;
                                case "24":
                                    ddlBin.Enabled = true;
                                    break;
                                case "25":
                                    ddlAgent.Enabled = true;
                                    break;
                                case "26":
                                    DdlAtmtype.Enabled = true;
                                    break;
                                case "27":
                                    ddlCycle.Enabled = true;
                                    break;
                                case "28":
                                    ddlPartner.Enabled = true;
                                    break;

                            }
                        }
                    }
                    //objRpt.Write("Report Filter option is enabled as per configuration");BindNostroName
                    // objRpt.BindReportGroupName(ddlreportgroup, Session["FinId"].ToString(), ddlReportFilter.SelectedValue, PageName);
                    objRpt.BindNostroNamecurrency(ddlreportgroup, Session["FinId"].ToString(), ddlReportFilter.SelectedValue, PageName);
                    if (ddlReportFilter.SelectedValue == "7" || ddlReportFilter.SelectedValue == "8")
                    {
                        for (int i = 0; i < gvTxnPresentAbsent.Rows.Count; i++)
                        {
                            GridViewRow gvTxnPresentAbs = gvTxnPresentAbsent.Rows[i];
                            DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlTxnPresentAbsent");
                            //ddlTxnPresentAbs.SelectedIndex = Convert.ToInt32(ddlTxnPresentAbs.Items.FindByText("Present"));
                            ddlTxnPresentAbs.SelectedValue = "P";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                objRpt.Write("Exception in selecting Report Filter : " + ex.Message.ToString());
            }
        }
        protected void ddlAgent_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //iiiiiiiiiiiiiii
            }
            catch (Exception Ex)
            { objRpt.Write("Exception : " + Ex.ToString()); }
        }
        private void FetchLoadPageDetails()
        {

            objRpt.Write("FetchLoadPageDetails method called");
            if (Request.QueryString["id"] != null)
            {
                if ((HttpContext.Current.Session["PFinId"].ToString() != null) || (HttpContext.Current.Session["FinId"].ToString() != ""))
                {
                    objRpt.BindChildBank(ddlFinId, Session["FinId"].ToString(), PageName, false);
                }
                else
                {
                    objRpt.BindChildBank(ddlFinId, Session["FinId"].ToString(), PageName, true);
                }
                objRpt.BindReportList(Request.QueryString["id"].ToString(), ddlReportFilter, PageName);
                if (Request.QueryString["id"].ToString() == "49" || Request.QueryString["id"].ToString() == "261")
                {

                }
                else if (Request.QueryString["id"].ToString() != "49" || Request.QueryString["id"].ToString() != "261")
                {
                    ddlReportFilter.SelectedIndex = 1;
                    ddlReportFilter_SelectedIndexChanged(null, null);
                }
                objRpt.BindTransactionType(ddlTxnType, Session["FinId"].ToString(), PageName);
                objRpt.BindNetwork(ddlNetworkName, Session["FinId"].ToString(), PageName);
                objRpt.BindTransactionNature(ddlTxnNature, Session["FinId"].ToString(), PageName);
                objRpt.BindReconType(ddlReconType, Session["FinId"].ToString(), PageName);
                objRpt.BindDeviceType(ddlDeviceType, Session["FinId"].ToString(), PageName);
                objRpt.BindFileType(ddlFileType, Session["FinId"].ToString(), PageName);
                objRpt.BindCurrencyCode(ddlCurrencyCode, Session["FinId"].ToString(), PageName);
                objRpt.BindDisputeStatus(ddlDisputeStatus, Session["FinId"].ToString(), PageName);
                objRpt.BindEntity(ddlBaseentity, Session["FinId"].ToString(), PageName);
                objRpt.BindCycle(ddlCycle, Session["FinId"].ToString(), PageName);
                objRpt.BindBin(ddlBin, Session["FinId"].ToString(), PageName);
                objRpt.BindCardType(ddlcardtype, PageName);
                objRpt.BindAgentName(ddlAgent, Session["FinId"].ToString(), Session["UserName"].ToString(), PageName);
                objRpt.BindTerminalType(Session["FinId"].ToString(), DdlAtmtype);
                gvTxnPresentAbsent.DataSource = objRpt.BindEntityMergedNetwork(Session["FinId"].ToString(), PageName);
                gvTxnPresentAbsent.DataBind();
                gvResponseCode.DataSource = objRpt.BindEntityMergedNetwork(Session["FinId"].ToString(), PageName);
                gvResponseCode.DataBind();
                gvTxnTextFiled.DataSource = objRpt.BindTextFilter(Session["FinId"].ToString(), PageName);
                gvTxnTextFiled.DataBind();
                objRpt.BindPartner(ddlPartner, Session["FinId"].ToString(), PageName);
            }

        }

        public bool Assigning_Parameters()
        {
            if (ddlReportFilter.SelectedValue != "")
            {
                switch (ddlReportFilter.SelectedValue)
                {
                    case "5":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            int cnt = 0;
                            for (int i = 0; i < gvTxnPresentAbsent.Rows.Count; i++)
                            {
                                GridViewRow gvTxnPresentAbs = gvTxnPresentAbsent.Rows[i];
                                DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlTxnPresentAbsent");
                                if (ddlTxnPresentAbs.SelectedValue == "0" && ddlTxnPresentAbs.SelectedValue != "A")
                                {
                                    cnt++;
                                }
                            }
                            if (cnt == gvTxnPresentAbsent.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Transaction Present /Absent Filter.')", true);
                                return false;
                            }
                            else if (cnt > 3)//change for addtional entity create 2 to 3
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select Two way matched Entities Form Transaction Present /Absent')", true);
                                return false;
                            }
                        }
                        else
                        {
                            int cnt = 0;
                            for (int i = 0; i < gvTxnPresentAbsent.Rows.Count; i++)
                            {
                                GridViewRow gvTxnPresentAbs = gvTxnPresentAbsent.Rows[i];
                                DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlTxnPresentAbsent");
                                if (ddlTxnPresentAbs.SelectedValue == "0" || ddlTxnPresentAbs.SelectedValue == "A")
                                {
                                    cnt++;
                                }
                            }
                            if (cnt == gvTxnPresentAbsent.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Present /Absent Filter.')", true);
                                return false;
                            }
                            else if (cnt > 3)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Transaction Present /Absent you have choosed should not be more or less than Two Entity')", true);
                                return false;
                            }
                        }
                        break;
                    case "6":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            int cnt = 0;
                            for (int i = 0; i < gvTxnPresentAbsent.Rows.Count; i++)
                            {
                                GridViewRow gvTxnPresentAbs = gvTxnPresentAbsent.Rows[i];
                                DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlTxnPresentAbsent");
                                if (ddlTxnPresentAbs.SelectedValue == "0" && ddlTxnPresentAbs.SelectedValue != "A")
                                {
                                    cnt++;
                                }
                            }
                            if (cnt == gvTxnPresentAbsent.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Transaction Present /Absent Filter.')", true);
                                return false;
                            }
                            else if (cnt > 4)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select Three way matched Entities Form Transaction Present /Absent')", true);
                                return false;
                            }
                        }
                        else
                        {
                            int cnt = 0;
                            for (int i = 0; i < gvTxnPresentAbsent.Rows.Count; i++)
                            {
                                GridViewRow gvTxnPresentAbs = gvTxnPresentAbsent.Rows[i];
                                DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlTxnPresentAbsent");
                                if (ddlTxnPresentAbs.SelectedValue == "0" && ddlTxnPresentAbs.SelectedValue != "A")
                                {
                                    cnt++;
                                }
                            }
                            if (cnt == gvTxnPresentAbsent.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Present /Absent Filter.')", true);
                                return false;
                            }
                            else if (cnt > 4)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Transaction Present /Absent you have choosed should not be more or less than Two Entity')", true);
                                return false;
                            }
                        }
                        break;
                    case "7":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            int cnt = 0;
                            for (int i = 0; i < gvTxnPresentAbsent.Rows.Count; i++)
                            {
                                GridViewRow gvTxnPresentAbs = gvTxnPresentAbsent.Rows[i];
                                DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlTxnPresentAbsent");
                                // if (ddlTxnPresentAbs.SelectedValue != "0" && ddlTxnPresentAbs.SelectedValue != "A")
                                if (ddlTxnPresentAbs.SelectedValue != "0" && ddlTxnPresentAbs.SelectedValue == "P")
                                {
                                    cnt++;
                                }
                            }
                            //if (cnt = gvTxnPresentAbsent.Rows.Count)
                            //{
                            //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Transaction Present /Absent Filter.')", true);
                            //    return false;
                            //}
                            if (cnt < 4)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select All the Entities Form Transaction Present /Absent')", true);
                                return false;
                            }
                        }
                        else
                        {
                            int cnt = 0;
                            for (int i = 0; i < gvTxnPresentAbsent.Rows.Count; i++)
                            {
                                GridViewRow gvTxnPresentAbs = gvTxnPresentAbsent.Rows[i];
                                DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlTxnPresentAbsent");
                                if (ddlTxnPresentAbs.SelectedValue != "0" && ddlTxnPresentAbs.SelectedValue == "P")
                                {
                                    cnt++;
                                }
                            }
                            //if (cnt == gvTxnPresentAbsent.Rows.Count)
                            //{
                            //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Present /Absent Filter.')", true);
                            //    return false;
                            //}
                            if (cnt < 4)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Transaction Present /Absent you have choosed should not be less than Four Entity')", true);
                                return false;
                            }

                        }
                        break;
                    case "8":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            int cnt = 0;
                            int abscnt = 0;
                            for (int i = 0; i < gvTxnPresentAbsent.Rows.Count; i++)
                            {
                                GridViewRow gvTxnPresentAbs = gvTxnPresentAbsent.Rows[i];
                                DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlTxnPresentAbsent");
                                if (ddlTxnPresentAbs.SelectedValue == "0")
                                {
                                    cnt++;
                                }
                                if (ddlTxnPresentAbs.SelectedValue == "A")
                                {
                                    abscnt++;
                                }
                            }
                            if (abscnt > 1 && cnt < 3)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select one Absent case and Three Present Case Entities For Un-Reconcilation')", true);
                                return false;
                            }
                            if (cnt == gvTxnPresentAbsent.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Transaction Present /Absent Filter.')", true);
                                return false;
                            }
                            //else if (cnt < 4 || cnt > 4)
                            //{
                            //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select All the Entities Form Transaction Present /Absent')", true);
                            //    return false;
                            //}
                        }
                        else
                        {
                            int cnt = 0;
                            int abscnt = 0;
                            for (int i = 0; i < gvTxnPresentAbsent.Rows.Count; i++)
                            {
                                GridViewRow gvTxnPresentAbs = gvTxnPresentAbsent.Rows[i];
                                DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlTxnPresentAbsent");
                                if (ddlTxnPresentAbs.SelectedValue == "0")
                                {
                                    cnt++;
                                }
                                if (ddlTxnPresentAbs.SelectedValue == "A")
                                {
                                    abscnt++;
                                }
                            }
                            if (abscnt > 1 && cnt < 3)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select one Absent case and Three Present Case Entities For Un-Reconcilation')", true);
                                return false;
                            }
                            if (cnt == gvTxnPresentAbsent.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Present /Absent Filter.')", true);
                                return false;
                            }
                        }
                        break;
                    case "9":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            int cnt = 0;
                            int abscnt = 0;
                            for (int i = 0; i < gvTxnPresentAbsent.Rows.Count; i++)
                            {
                                GridViewRow gvTxnPresentAbs = gvTxnPresentAbsent.Rows[i];
                                DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlTxnPresentAbsent");
                                if (ddlTxnPresentAbs.SelectedValue == "0")
                                {
                                    cnt++;
                                }
                                if (ddlTxnPresentAbs.SelectedValue == "A")
                                {
                                    abscnt++;
                                }
                            }
                            if (abscnt > 1 && (cnt > 2 || cnt < 2))
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select one Absent case and Two Present Case Entities For Un-Reconcilation')", true);
                                return false;
                            }
                            if (cnt == gvTxnPresentAbsent.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Transaction Present /Absent Filter.')", true);
                                return false;
                            }
                            //else if (cnt < 4 || cnt > 4)
                            //{
                            //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select All the Entities Form Transaction Present /Absent')", true);
                            //    return false;
                            //}
                        }
                        else
                        {
                            int cnt = 0;
                            int abscnt = 0;
                            for (int i = 0; i < gvTxnPresentAbsent.Rows.Count; i++)
                            {
                                GridViewRow gvTxnPresentAbs = gvTxnPresentAbsent.Rows[i];
                                DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlTxnPresentAbsent");
                                if (ddlTxnPresentAbs.SelectedValue == "0")
                                {
                                    cnt++;
                                }
                                if (ddlTxnPresentAbs.SelectedValue == "A")
                                {
                                    abscnt++;
                                }
                            }
                            if (abscnt > 1 && (cnt > 2 || cnt < 2))
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select one Absent case and Three Present Case Entities For Un-Reconcilation')", true);
                                return false;
                            }
                            if (cnt == gvTxnPresentAbsent.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Present /Absent Filter.')", true);
                                return false;
                            }
                        }
                        break;
                    case "10":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            int cnt = 0;
                            int abscnt = 0;
                            for (int i = 0; i < gvTxnPresentAbsent.Rows.Count; i++)
                            {
                                GridViewRow gvTxnPresentAbs = gvTxnPresentAbsent.Rows[i];
                                DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlTxnPresentAbsent");
                                if (ddlTxnPresentAbs.SelectedValue == "0")
                                {
                                    cnt++;
                                }
                                if (ddlTxnPresentAbs.SelectedValue == "A")
                                {
                                    abscnt++;
                                }
                            }
                            if (abscnt > 1 && (cnt > 1 || cnt < 1))
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select One Absent case and One Present Case Entities For Un-Reconcilation')", true);
                                return false;
                            }
                            if (cnt == gvTxnPresentAbsent.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Transaction Present /Absent Filter.')", true);
                                return false;
                            }
                            //else if (cnt < 4 || cnt > 4)
                            //{
                            //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select All the Entities Form Transaction Present /Absent')", true);
                            //    return false;
                            //}
                        }
                        else
                        {
                            int cnt = 0;
                            int abscnt = 0;
                            for (int i = 0; i < gvTxnPresentAbsent.Rows.Count; i++)
                            {
                                GridViewRow gvTxnPresentAbs = gvTxnPresentAbsent.Rows[i];
                                DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlTxnPresentAbsent");
                                if (ddlTxnPresentAbs.SelectedValue == "0")
                                {
                                    cnt++;
                                }
                                if (ddlTxnPresentAbs.SelectedValue == "A")
                                {
                                    abscnt++;
                                }
                            }
                            if (abscnt > 1 && (cnt > 1 || cnt < 1))
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Please Select One Absent case and One Present Case Entities For Un-Reconcilation')", true);
                                return false;
                            }
                            if (cnt == gvTxnPresentAbsent.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Present /Absent Filter.')", true);
                                return false;
                            }
                        }
                        break;
                    case "12":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            int cnt = 0;
                            for (int i = 0; i < gvTxnPresentAbsent.Rows.Count; i++)
                            {
                                GridViewRow gvTxnPresentAbs = gvTxnPresentAbsent.Rows[i];
                                DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlTxnPresentAbsent");
                                if (ddlTxnPresentAbs.SelectedValue == "0" && ddlTxnPresentAbs.SelectedValue != "A")
                                {
                                    cnt++;
                                }
                            }
                            if (cnt == gvTxnPresentAbsent.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Transaction Date ,Transaction Present /Absent Filter.')", true);
                                return false;
                            }
                        }
                        else
                        {
                            int cnt = 0;
                            for (int i = 0; i < gvTxnPresentAbsent.Rows.Count; i++)
                            {
                                GridViewRow gvTxnPresentAbs = gvTxnPresentAbsent.Rows[i];
                                DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlTxnPresentAbsent");
                                if (ddlTxnPresentAbs.SelectedValue == "0")
                                {
                                    cnt++;
                                }
                            }

                            if (cnt == gvTxnPresentAbsent.Rows.Count)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Present /Absent Filter.')", true);
                                return false;
                            }
                        }
                        break;
                    case "13":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            int cnt = 0;
                            foreach (ListItem item in chkTerminalId.Items)
                            {
                                if (item.Selected)
                                {
                                    cnt++;
                                }
                            }
                            if (cnt == 0)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Date and Terminal Id.')", true);
                                return false;
                            }
                        }
                        else
                        {
                            int cnt = 0;
                            foreach (ListItem item in chkTerminalId.Items)
                            {
                                if (item.Selected)
                                {
                                    cnt++;
                                }
                            }
                            if (cnt == 0)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Terminal Id. ')", true);
                                return false;
                            }
                        }
                        break;
                    case "18":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Date and Dispute Status ')", true);
                                return false;

                            }
                        }
                        else
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Dispute Status ')", true);
                                return false;
                            }
                        }
                        break;
                    case "15":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {

                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Date ')", true);
                            return false;

                        }

                        break;
                    case "19":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Date and Dispute Status')", true);
                                return false;
                            }
                        }
                        else
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Dispute Status')", true);
                                return false;
                            }
                        }
                        break;

                    case "20":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Date and Dispute Status')", true);
                                return false;
                            }
                        }
                        else
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Dispute Status')", true);
                                return false;
                            }
                        }
                        break;
                    case "21":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Date and Dispute Status')", true);
                                return false;
                            }
                        }
                        else
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Dispute Status')", true);
                                return false;
                            }
                        }
                        break;
                    case "22":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Date and Dispute Status')", true);
                                return false;
                            }
                        }
                        //else
                        //{
                        //    if (ddlDisputeStatus.SelectedValue == "")
                        //    {
                        //        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Dispute Status')", true);
                        //        return false;
                        //    }
                        //}
                        break;
                    case "23":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Date and Dispute Status')", true);
                                return false;
                            }
                        }
                        else
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Dispute Status')", true);
                                return false;
                            }
                        }
                        break;
                    case "24":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Date and Dispute Status')", true);
                                return false;
                            }
                        }
                        else
                        {
                            if (ddlDisputeStatus.SelectedValue == "0")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Dispute Status')", true);
                                return false;
                            }
                        }
                        break;
                    case "25":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Date and Dispute Status')", true);
                                return false;
                            }
                        }
                        else
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Dispute Status')", true);
                                return false;
                            }
                        }
                        break;
                    case "26":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Date and Dispute Status')", true);
                                return false;
                            }
                        }
                        else
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Dispute Status')", true);
                                return false;
                            }
                        }
                        break;
                    case "27":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Date and Dispute Status')", true);
                                return false;
                            }
                        }
                        else
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Dispute Status')", true);
                                return false;
                            }
                        }
                        break;
                    case "28":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Date and Dispute Status')", true);
                                return false;
                            }
                        }
                        else
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Dispute Status')", true);
                                return false;
                            }
                        }
                        break;
                    case "29":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Date and Dispute Status')", true);
                                return false;
                            }
                        }
                        else
                        {
                            if (ddlDisputeStatus.SelectedValue == "")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Dispute Status')", true);
                                return false;
                            }
                        }
                        break;
                    case "11":
                        if (txtStartTransactionDate.Text == "" && txtEndTransactionDate.Text == "")
                        {
                            if (ddlNetworkName.SelectedValue == "0")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Transaction Date and Network Name')", true);
                                return false;
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert(Please Select Transaction Date')", true);
                                return false;
                            }
                        }
                        break;
                }
            }

            //if ((rblRptExport.Checked == true) && (ddlRptExport.SelectedIndex == 0))
            //{
            //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Select the Export Option');", true);
            //    return false;
            //}

            objRpt.ReportFilter = ddlReportFilter.SelectedValue;
            objRpt.SettlementFromDate = (txtStartSettlementDate.Text.Trim() != "") ? Convert.ToDateTime(txtStartSettlementDate.Text.Trim()).ToString("dd-MMM-yy") : "";
            objRpt.SettlementToDate = (txtEndSettlementDate.Text.Trim() != "") ? Convert.ToDateTime(txtEndSettlementDate.Text.Trim()).ToString("dd-MMM-yy") : "";

            objRpt.TransactionFromDate = (txtStartTransactionDate.Text.Trim() != "") ? Convert.ToDateTime(txtStartTransactionDate.Text.Trim()).ToString("dd-MMM-yy") : "";
            objRpt.TransactionToDate = (txtEndTransactionDate.Text.Trim() != "") ? Convert.ToDateTime(txtEndTransactionDate.Text.Trim()).ToString("dd-MMM-yy") : "";

            objRpt.TransactionFromTime = (txtTxnStartTime.Text.Trim() != "") ? txtTxnStartTime.Text.Trim() : "";

            objRpt.TransactionToTime = (txtTxnEndTime.Text.Trim() != "") ? txtTxnEndTime.Text.Trim() : "";
            if (ddlNetworkName != null && ddlNetworkName.Items.Count > 0 && ddlNetworkName.SelectedIndex != 0)
            {
                //if (ddlReportFilter.SelectedValue == "11" || ddlReportFilter.SelectedValue == "12")
                //{
                //    objRpt.NetworkName = (ddlNetworkName.SelectedValue == "Select Network") ? "" : ddlNetworkName.SelectedValue;
                //}
                //else
                //{
                objRpt.NetworkName = (ddlNetworkName.SelectedItem.Text.Trim() == "Select Network") ? "" : ddlNetworkName.SelectedItem.Text.Trim();
            }
            //}

            if (ddlTxnType != null && ddlTxnType.Items.Count > 0)
                objRpt.TransactionType = (ddlTxnType.SelectedValue.Trim() == "Select Transaction Type") ? "" : ddlTxnType.SelectedValue.Trim();
            if (ddlTxnNature != null && ddlTxnNature.Items.Count > 0)
                objRpt.TransactionNature = (ddlTxnNature.SelectedValue.Trim() == "0") ? "0" : ddlTxnNature.SelectedValue.Trim();
            if (ddlBaseentity != null && ddlBaseentity.Items.Count > 0)
                objRpt.ReasonCode = (ddlBaseentity.SelectedValue.Trim() == "0") ? "" : ddlBaseentity.SelectedValue.Trim();
            if (ddlReconType != null && ddlReconType.Items.Count > 0)
                objRpt.ReconType = (ddlReconType.SelectedValue.Trim() == "0") ? "" : ddlReconType.SelectedValue.Trim();
            if (ddlDeviceType != null && ddlDeviceType.Items.Count > 0)
                objRpt.DeviceType = ddlDeviceType.SelectedItem.Text.Trim();
            if (ddlFileType != null && ddlFileType.Items.Count > 0)
                objRpt.FileType = ddlFileType.SelectedValue.Trim();
            if (ddlCurrencyCode != null && ddlCurrencyCode.Items.Count > 0)
                objRpt.CurrencyCode = ddlCurrencyCode.SelectedValue.Trim();
            if (ddlDisputeStatus != null && ddlDisputeStatus.Items.Count > 0)
                objRpt.DisputeStatus = ddlDisputeStatus.SelectedValue.Trim();
            if (ddlcardtype != null && ddlcardtype.Items.Count > 0)
                objRpt.CardType = (ddlcardtype.SelectedValue.Trim() == "--Select--") ? "" : ddlcardtype.SelectedValue.Trim();
            if (ddlreportgroup != null && ddlreportgroup.Items.Count > 0)
                objRpt.ReportGroup = (ddlreportgroup.SelectedValue.Trim() == "--Select--") ? "" : ddlreportgroup.SelectedValue.Trim();
            if (ddlDomInt != null && ddlDomInt.Items.Count > 0)
                objRpt.DomInt = (ddlDomInt.SelectedValue.Trim() == "--Select--") ? "" : ddlDomInt.SelectedValue.Trim();
            if (ddlCycle != null && ddlCycle.Items.Count > 0)
                objRpt.Cycle = (ddlCycle.SelectedValue.Trim() == "0") ? "" : ddlCycle.SelectedValue.Trim();
            if (ddlPartner != null && ddlPartner.Items.Count > 0)
                objRpt.Partner = (ddlPartner.SelectedValue.Trim() == "0") ? "" : ddlPartner.SelectedValue.Trim();
            if (ddlBin != null && ddlBin.Items.Count > 0)
                objRpt.Bin = (ddlBin.SelectedValue.Trim() == "--Select--") ? "" : ddlBin.SelectedValue.Trim();
            if (ddlAgent != null && ddlAgent.Items.Count > 0)
                objRpt.Agent = (ddlAgent.SelectedValue.Trim() == "--Select--") ? "" : ddlAgent.SelectedValue.Trim();
            if (DdlAtmtype != null && DdlAtmtype.Items.Count > 0)
                objRpt.ATMType = (DdlAtmtype.SelectedValue.Trim() == "--Select--") ? "" : DdlAtmtype.SelectedValue.Trim();

            string AvaliableEntity = string.Empty;
            string AvaliableEntityForUnrecon = string.Empty;
            string AbsentCaseEntity = string.Empty;
            string TxtField = String.Empty;
            if (ddlReportFilter.SelectedValue == "5" || ddlReportFilter.SelectedValue == "6" || ddlReportFilter.SelectedValue == "7" || ddlReportFilter.SelectedValue == "8" || ddlReportFilter.SelectedValue == "9" || ddlReportFilter.SelectedValue == "10" || ddlReportFilter.SelectedValue == "12" || ddlReportFilter.SelectedValue == "31" || ddlReportFilter.SelectedValue == "32" || ddlReportFilter.SelectedValue == "34" || ddlReportFilter.SelectedValue == "37" || ddlReportFilter.SelectedValue == "46" || ddlReportFilter.SelectedValue == "47" || ddlReportFilter.SelectedValue == "22" || ddlReportFilter.SelectedValue == "98" || ddlReportFilter.SelectedValue == "99" || ddlReportFilter.SelectedValue == "104" || ddlReportFilter.SelectedValue == "141" || ddlReportFilter.SelectedValue == "144")
            {

                for (int i = 0; i < gvTxnPresentAbsent.Rows.Count; i++)
                {
                    GridViewRow gvTxnPresentAbs = gvTxnPresentAbsent.Rows[i];
                    DropDownList ddlTxnPresentAbs = (DropDownList)gvTxnPresentAbs.Cells[2].FindControl("ddlTxnPresentAbsent");

                    if (ddlTxnPresentAbs.SelectedValue != "0")
                    {
                        if (gvTxnPresentAbs.Cells[1].Text == "ATM/POS")
                        {
                            gvTxnPresentAbs.Cells[1].Text = "ATM";
                        }
                        else if (gvTxnPresentAbs.Cells[1].Text == "MEMBER/NOSTRO")
                        {
                            gvTxnPresentAbs.Cells[1].Text = "MEMBER";
                        }

                        if (ddlTxnPresentAbs.SelectedValue == "P")
                        {
                            if (AvaliableEntity == "")
                            {
                                AvaliableEntity = gvTxnPresentAbs.Cells[1].Text.Replace("&nbsp;", "") + "|" + ddlTxnPresentAbs.SelectedValue.Trim();
                            }
                            else
                            {
                                AvaliableEntity = AvaliableEntity + "$" + gvTxnPresentAbs.Cells[1].Text.Replace("&nbsp;", "") + "|" + ddlTxnPresentAbs.SelectedValue.Trim();
                            }
                        }

                        else if (ddlTxnPresentAbs.SelectedValue == "A")
                        {
                            if (AbsentCaseEntity == "")
                            {
                                AbsentCaseEntity = gvTxnPresentAbs.Cells[1].Text.Replace("&nbsp;", "") + "|" + ddlTxnPresentAbs.SelectedValue.Trim();

                            }
                            else
                            {
                                AbsentCaseEntity = AbsentCaseEntity + "$" + gvTxnPresentAbs.Cells[1].Text.Replace("&nbsp;", "") + "|" + ddlTxnPresentAbs.SelectedValue.Trim();
                            }
                        }
                    }
                    if (gvTxnPresentAbs.Cells[1].Text == "ATM")
                    {
                        gvTxnPresentAbs.Cells[1].Text = "ATM/POS";
                    }
                    else if (gvTxnPresentAbs.Cells[1].Text == "MEMBER")
                    {
                        gvTxnPresentAbs.Cells[1].Text = "MEMBER/NOSTRO";
                    }
                }

                if (ddlReportFilter.SelectedValue == "6" || ddlReportFilter.SelectedValue == "12")
                {
                    string[] words = AvaliableEntity.Split('$');
                    int PRESABST = words.Length;
                    if (PRESABST >= 3)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select any two entites')", true);
                        return false;
                    }


                }
                if (ddlReportFilter.SelectedValue == "5")
                {
                    string[] words = AvaliableEntity.Split('$');
                    int PRESABST = words.Length;
                    if (PRESABST == 4)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select any three entites')", true);
                        return false;
                    }


                }
            }

            //FOR TEXT FIELD
            for (int i = 0; i < gvTxnTextFiled.Rows.Count; i++)
            {
                GridViewRow gvTextFiled = gvTxnTextFiled.Rows[i];
                //Label ddlTxnPresentAbs = (DropDownList)gvTextFiled.Cells[2].FindControl("ddlTxnPresentAbsent");
                TextBox txtTxnTextField = (TextBox)gvTextFiled.Cells[1].FindControl("txtFieldValue");

                if (txtTxnTextField.Text.Trim() != "")
                {
                    if (TxtField == "" || TxtField == null)
                    {

                        TxtField = gvTextFiled.Cells[0].Text.Replace("&nbsp;", "") + "|" + txtTxnTextField.Text.Trim();
                    }
                    else
                    {
                        TxtField = TxtField + "$" + gvTextFiled.Cells[0].Text.Replace("&nbsp;", "") + "|" + txtTxnTextField.Text.Trim();
                    }
                }
            }
            objRpt.TextField = TxtField == "" ? "" : TxtField;
            objRpt.TransactionPresentAbsent = AvaliableEntity + (AbsentCaseEntity == "" ? "" : "$" + AbsentCaseEntity);
            Session["EntityWay"] = objRpt.TransactionPresentAbsent;
            Session["AbsCaseEntityWay"] = AbsentCaseEntity;

            for (int i = 0; i < gvResponseCode.Rows.Count; i++)
            {

                GridViewRow gvResCode = gvResponseCode.Rows[i];
                DropDownList ResponseType = (DropDownList)gvResCode.Cells[2].FindControl("ddlResponseType");
                if (ResponseType.SelectedValue != "0")
                {
                    if (objRpt.TransactionResponse != "")
                        objRpt.TransactionResponse = objRpt.TransactionResponse + "$" + gvResCode.Cells[1].Text.Replace("&nbsp;", "") + "|" + ResponseType.SelectedValue.Trim();
                    else
                        objRpt.TransactionResponse = gvResCode.Cells[1].Text.Replace("&nbsp;", "") + "|" + ResponseType.SelectedValue.Trim();
                }
            }

            //Txn Response Code
            for (int i = 0; i < gvResponseCode.Rows.Count; i++)
            {
                GridViewRow grFilterRow = gvResponseCode.Rows[i];
                TextBox txtVal = (TextBox)grFilterRow.Cells[3].FindControl("txtResposeCode");
                if (txtVal.Text.Trim() != "")
                {
                    if (objRpt.ResponseCode != "" && objRpt.ResponseCode != null)
                        objRpt.ResponseCode = objRpt.ResponseCode + "|" + grFilterRow.Cells[1].Text.Replace("&nbsp;", "") + "~" + txtVal.Text.Trim();
                    else
                        objRpt.ResponseCode = grFilterRow.Cells[1].Text.Replace("&nbsp;", "") + "~" + txtVal.Text.Trim();
                }
            }



            List<string> PosId = (from item in chkPosId.Items.Cast<ListItem>()
                                  where item.Selected
                                  select item.Value).ToList();
            if (PosId.Count > 1800)
                objRpt.PosId = "ALL";
            else
                objRpt.PosId = string.Join("$", PosId);

            List<string> TerminalId = (from item in chkTerminalId.Items.Cast<ListItem>()
                                       where item.Selected
                                       select item.Value).ToList();
            //if (TerminalId.Count < 1 && (Session["UserGroup"].ToString() == "597" || Session["UserGroup"].ToString() == "537"))
            //{
            //    TerminalId = objRpt.TerDetails(Session["UserGroup"].ToString(), Session["UserId"].ToString());
            //}
            if (TerminalId.Count > 1800)
                objRpt.TerminalId = "ALL";
            else
                objRpt.TerminalId = string.Join("$", TerminalId);

            List<string> MerchantId = (from item in chkMerchantId.Items.Cast<ListItem>()
                                       where item.Selected
                                       select item.Value).ToList();
            objRpt.MerchantName = string.Join("$", MerchantId);

            List<string> Branch = (from item in chkBranch.Items.Cast<ListItem>()
                                   where item.Selected
                                   select item.Value).ToList();
            objRpt.Branch = string.Join("$", Branch);

            String PFinID = "";
            if (HttpContext.Current.Session["PFinId"].ToString() == "")
            {
                objRpt.PFinId = Session["FinId"].ToString();
                PFinID = Session["FinId"].ToString();
                objRpt.FinId = ddlFinId.SelectedValue;
            }
            else
            {
                objRpt.PFinId = ddlFinId.SelectedValue;
                PFinID = ddlFinId.SelectedValue;
                objRpt.FinId = ddlFinId.SelectedValue;
            }

            if (ddlReportFilter.SelectedValue == "5" || ddlReportFilter.SelectedValue == "6" || ddlReportFilter.SelectedValue == "7")
            {
                objRpt.FilterType = "Reconcile";
            }
            else if (ddlReportFilter.SelectedValue == "8" || ddlReportFilter.SelectedValue == "9" || ddlReportFilter.SelectedValue == "10")
            {
                objRpt.FilterType = "UnReconcile";
            }
            if (ddlReportFilter.SelectedValue == "1")
            {
                objRpt.BindAuditTrialReport(ddlFinId.SelectedValue, PFinID, txtStartSettlementDate.Text, txtEndSettlementDate.Text);
            }
            else if (ddlReportFilter.SelectedValue == "3")
            {
                objRpt.BindExtractionReport(ddlFinId.SelectedValue, PFinID, txtStartSettlementDate.Text, txtEndSettlementDate.Text, txtStartTransactionDate.Text, txtEndTransactionDate.Text, ddlNetworkName.SelectedValue);
            }
            else if (ddlReportFilter.SelectedValue == "4")
            {
                objRpt.BindUploadReport(ddlFinId.SelectedValue, PFinID, txtStartSettlementDate.Text, txtEndSettlementDate.Text, txtStartTransactionDate.Text, txtEndTransactionDate.Text, ddlNetworkName.SelectedValue);
            }
            //else if (ddlReportFilter.SelectedValue == "31")
            //if (ddlReportFilter.SelectedValue == "1")
            //{
            //    objRpt.BindAuditTrialReport(Session["FinId"].ToString(), txtStartSettlementDate.Text, txtEndSettlementDate.Text);
            //}
            //else if (ddlReportFilter.SelectedValue == "3")
            //{
            //    objRpt.BindExtractionReport(Session["FinId"].ToString(), txtStartSettlementDate.Text, txtEndSettlementDate.Text, txtStartSettlementDate.Text, txtEndTransactionDate.Text, ddlNetworkName.SelectedValue);
            //}
            //else if (ddlReportFilter.SelectedValue == "4")
            //{
            //    objRpt.BindUploadReport(Session["FinId"].ToString(), txtStartSettlementDate.Text, txtEndSettlementDate.Text, txtStartSettlementDate.Text, txtEndTransactionDate.Text, ddlNetworkName.SelectedValue);
            //}
            else if (ddlReportFilter.SelectedValue == "31")
            {
                //objRpt.BindSettlementProcessReport(ddlFinId.SelectedValue, PFinID, txtStartSettlementDate.Text, txtEndSettlementDate.Text);
                objRpt.BindSettlementProcessReport(ddlFinId.SelectedValue, PFinID, txtStartSettlementDate.Text, txtEndSettlementDate.Text);
            }

            objRpt.RenderReport(ddlReportFilter.SelectedValue, PageName);
            return true;
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                objRpt.Write("btnFilter_Click event is clicked");
                if (ddlReportFilter.SelectedValue == "0")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Select the Report Name')", true);
                    return;
                }

                if (Assigning_Parameters() == true)
                {
                    if (objRpt.ErrorMsg != "")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + objRpt.ErrorMsg + "')", true);
                        return;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "POPUP", "window.open('RptViewer.aspx')", true);
                        objRpt.Write("Reports page is ended Now page is redirect to RptViewer.aspx");
                    }
                }
            }
            catch (Exception ex)
            {
                objRpt.Write("Exception in Reports page on button Filter click event : " + ex.Message.ToString());

            }
        }
        protected void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                objRpt.Write("btnExport_Click event is clicked");
                if (ddlReportFilter.SelectedValue == "0")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Select the Report Name');", true);
                    return;
                }
                if (Assigning_Parameters() == true)
                {
                    if (objRpt.ErrorMsg != "")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + objRpt.ErrorMsg + "');", true);
                        return;
                    }
                    else
                    {
                        DataSet DS = new DataSet();
                        HttpResponse response = HttpContext.Current.Response;
                        string RptFileNameDate = ((objRpt.SettlementFromDate != "") ? objRpt.SettlementFromDate : objRpt.TransactionFromDate);
                        RptFileNameDate = RptFileNameDate + " " + ((objRpt.FileType != "") ? objRpt.FileType : "");
                        if (HttpContext.Current.Session["ReportType"].ToString() == "M")
                        {
                            // When report type is 'M', then it considers as multiple sheets excel report
                            if (ddlRptExport.SelectedItem.Text == "EXCEL")
                            {
                                DataTable dt_multidata = objRpt.GetMultiSheetData(ddlReportFilter.SelectedValue);

                                string ReportFileName = ddlReportFilter.SelectedItem.Text + " " + RptFileNameDate + ".xlsx";

                                if (dt_multidata.Rows.Count > 0)
                                {
                                    using (XLWorkbook wb = new XLWorkbook())
                                    {

                                        foreach (DataRow row in dt_multidata.Rows)
                                        {
                                            objRpt.SetRptParamFormation(row["REPORT_EXTRA_VAR"].ToString(), row["REPORT_EXTRA_VAL"].ToString());
                                            DS = objRpt.Exportdata_Multi(row["REPORT_DB_OBJECT_TYPE"].ToString(),
                                                                row["REPORT_DB_OBJECT_NAME"].ToString(),
                                                                "",
                                                                "",
                                                                objRpt.OracleRptParamFormation(row["REPORT_DB_OBJECT_PARAM"].ToString()));
                                            DataTable dt1 = DS.Tables[0];

                                            wb.Worksheets.Add(dt1, row["SHEET_NAME"].ToString());
                                        }

                                        Response.Clear();
                                        Response.Buffer = true;
                                        Response.Charset = "";
                                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                                        Response.AddHeader("content-disposition", "attachment;filename=" + ReportFileName);
                                        HttpCookie MyCookie = new HttpCookie("DownloadTokenRpt");
                                        DateTime now = DateTime.Now;
                                        MyCookie.Value = now.ToString();
                                        MyCookie.Expires = now.AddHours(1);
                                        MyCookie.HttpOnly = false;
                                        Response.Cookies.Add(MyCookie);
                                        using (MemoryStream MyMemoryStream = new MemoryStream())
                                        {
                                            try
                                            {
                                                wb.SaveAs(MyMemoryStream);
                                                MyMemoryStream.WriteTo(Response.OutputStream);
                                                Response.Flush();
                                                // Response.End();  -- to avoid System.Threading.ThreadAbortException
                                                Response.SuppressContent = true;
                                                HttpContext.Current.ApplicationInstance.CompleteRequest();
                                            }
                                            catch (Exception ex1)
                                            {
                                                objRpt.Write("Exception in Reports page on button Export click event : " + ex1.Message.ToString());
                                            }

                                        }

                                    }
                                }
                                else
                                {
                                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Error occurred #43');", true);
                                    return;
                                }
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('This type of report does not support other format, instead use Excel');", true);
                                return;
                            }
                        }
                        else
                        {
                            DS = objRpt.Exportdata();
                            string batchTime = "";
                            string ProcName = "";
                            string colourCoding = "";

                            if (ddlRptExport.SelectedItem.Text == "EXCEL")
                            {

                                DataTable dt1 = DS.Tables[0];
                                DataTable dtDate = new DataTable();
                                dtDate = objRpt.GetTXNDate(txtStartSettlementDate.Text);
                                foreach (DataRow dr in dtDate.Rows)
                                {
                                    batchTime = dr["MAX_TIME"].ToString();
                                }

                                ProcName = HttpContext.Current.Session["ProcQry"].ToString();
                                dtDate = objRpt.GetColourCoding(ProcName);
                                foreach (DataRow dr in dtDate.Rows)
                                {
                                    colourCoding = dr["COLOUR_CODING"].ToString();
                                }
                                if (colourCoding == "Y" && batchTime != "")
                                {
                                    TimeSpan batch_Time;

                                    if (!TryParseBatchTime(batchTime, out batch_Time))
                                    {
                                        Console.WriteLine("Invalid batch time format.");
                                    }
                                    using (XLWorkbook wb = new XLWorkbook())
                                    {
                                        const int totalRowsLimit = 1048576;
                                        int totalRecordLen = dt1.Rows.Count;
                                        int sheetsCount = (int)Math.Ceiling((double)totalRecordLen / totalRowsLimit);
                                        for (int sheetIndex = 0; sheetIndex < sheetsCount; sheetIndex++)
                                        {
                                            DataTable destDt = dt1.Clone();
                                            int skipRows = sheetIndex * totalRowsLimit;
                                            int takeRows = Math.Min(totalRowsLimit, totalRecordLen - skipRows);

                                            destDt = dt1.AsEnumerable().Skip(skipRows).Take(takeRows).CopyToDataTable();
                                            var worksheet = wb.Worksheets.Add(destDt, "Report - Page " + (sheetIndex + 1).ToString());

                                            if (destDt.Columns.Contains("TXN_TIME"))
                                            {
                                                batch_Time = RoundToNearestFiveMinutes(batch_Time);

                                                for (int row = 0; row < destDt.Rows.Count; row++)
                                                {
                                                    TimeSpan txnTime;
                                                    if (TimeSpan.TryParse(destDt.Rows[row]["TXN_TIME"].ToString(), out txnTime))
                                                    {
                                                        TimeSpan timeDifference = batch_Time - txnTime;
                                                        if (timeDifference.TotalHours > 1)
                                                        {
                                                            for (int col = 1; col <= destDt.Columns.Count; col++)
                                                            {
                                                                worksheet.Cell(row + 2, col).Style.Fill.BackgroundColor = XLColor.Red;
                                                            }
                                                        }
                                                        // Else condition for invalid time format can be handled here if needed
                                                    }
                                                    else
                                                    {
                                                        // Handle invalid TXN_TIME format
                                                    }
                                                }
                                            }
                                        }
                                        string ReportFileName = ddlReportFilter.SelectedItem.Text + " " + RptFileNameDate + ".xlsx";
                                        Response.Clear();
                                        Response.Buffer = true;
                                        Response.Charset = "";
                                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                                        Response.AddHeader("content-disposition", "attachment;filename=" + ReportFileName);
                                        HttpCookie MyCookie = new HttpCookie("DownloadTokenRpt")
                                        {
                                            Value = DateTime.Now.ToString(),
                                            Expires = DateTime.Now.AddHours(1),
                                            HttpOnly = false
                                        };
                                        Response.Cookies.Add(MyCookie);

                                        using (MemoryStream MyMemoryStream = new MemoryStream())
                                        {
                                            wb.SaveAs(MyMemoryStream);
                                            Response.BinaryWrite(MyMemoryStream.ToArray());
                                            Response.Flush();
                                            Response.SuppressContent = true;
                                            HttpContext.Current.ApplicationInstance.CompleteRequest();
                                        }

                                    }
                                }
                                else
                                {
                                    using (XLWorkbook wb = new XLWorkbook())
                                    {
                                        int totalRowsLimit = 1048576;
                                        int totalRecordLen = dt1.Rows.Count;
                                        int remainingData = totalRecordLen + 1;
                                        int fromData = 1;
                                        int toData = totalRowsLimit;
                                        int sheetCount = 1;

                                        DataTable destDt = new DataTable();
                                        destDt = dt1.Clone();

                                        double divOfSheet = ((float)totalRecordLen / (float)totalRowsLimit);

                                        int sheetsCount = (int)Math.Ceiling(divOfSheet);

                                        totalRecordLen = totalRecordLen + sheetsCount;

                                        remainingData = remainingData + sheetsCount; // adding header count here

                                        toData = toData - 1;  // as we consider header part, we remove 1 row from total excel sheet limit


                                        do
                                        {
                                            destDt.Rows.Clear();
                                            if (fromData == 1)
                                            {
                                                dt1.AsEnumerable().Take(toData).CopyToDataTable(destDt, LoadOption.OverwriteChanges);
                                                wb.Worksheets.Add(destDt, "Report - Page " + sheetCount);
                                            }
                                            else
                                            {
                                                dt1.AsEnumerable().Skip(fromData).Take(toData).CopyToDataTable(destDt, LoadOption.OverwriteChanges);
                                                wb.Worksheets.Add(destDt, "Report - Page " + sheetCount);
                                            }
                                            fromData = toData + fromData - 1;
                                            if ((fromData + totalRowsLimit <= totalRecordLen))
                                            {
                                                toData = totalRowsLimit - 1;
                                            }
                                            else
                                            {
                                                toData = totalRecordLen - fromData;
                                            }
                                            sheetCount++;
                                            remainingData = remainingData - totalRowsLimit;
                                        } while (remainingData > 0);

                                        string ReportFileName = ddlReportFilter.SelectedItem.Text + " " + RptFileNameDate + ".xlsx";
                                        Response.Clear();
                                        Response.Buffer = true;
                                        Response.Charset = "";
                                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                                        Response.AddHeader("content-disposition", "attachment;filename=" + ReportFileName);
                                        HttpCookie MyCookie = new HttpCookie("DownloadTokenRpt");
                                        DateTime now = DateTime.Now;
                                        MyCookie.Value = now.ToString();
                                        MyCookie.Expires = now.AddHours(1);
                                        MyCookie.HttpOnly = false;
                                        Response.Cookies.Add(MyCookie);
                                        using (MemoryStream MyMemoryStream = new MemoryStream())
                                        {
                                            wb.SaveAs(MyMemoryStream);
                                            MyMemoryStream.WriteTo(Response.OutputStream);
                                            Response.Flush();
                                            // Response.End();  -- to avoid System.Threading.ThreadAbortException
                                            Response.SuppressContent = true;
                                            HttpContext.Current.ApplicationInstance.CompleteRequest();
                                        }
                                    }
                                }
                                //---Download more than 10 lakhs record in separate sheet ---Ended
                            }
                            else if (ddlRptExport.SelectedItem.Text == "XLS")
                            {

                                char quates = '\'';
                                Response.ClearContent();
                                Response.Buffer = true;
                                Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + ddlReportFilter.SelectedItem.Text + ".xls" + "\""));
                                Response.ContentType = "application/ms-excel";
                                DataTable dt = DS.Tables[0];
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

                                Response.Flush();
                                // Response.End();  -- to avoid System.Threading.ThreadAbortException
                                Response.SuppressContent = true;
                                HttpContext.Current.ApplicationInstance.CompleteRequest();

                            }

                            else if (ddlRptExport.SelectedItem.Text == "CSV")
                            {
                                HttpContext.Current.Response.Clear();

                                HttpContext.Current.Response.Buffer = true;
                                HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=\"" + ddlReportFilter.SelectedItem.Text + ".csv" + "\"");
                                HttpContext.Current.Response.Charset = string.Empty;
                                HttpContext.Current.Response.ContentType = "application/text";

                                StringBuilder sb = new StringBuilder();

                                DataTable dt = DS.Tables[0];

                                for (int k = 0; k < dt.Columns.Count; k++)
                                {
                                    sb.Append(dt.Columns[k].ColumnName + ',');
                                }

                                sb.Append("\r\n");
                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    for (int k = 0; k < dt.Columns.Count; k++)
                                    {
                                        sb.Append(dt.Rows[i][k].ToString().Replace(",", ";") + ',');
                                    }

                                    sb.Append("\r\n");

                                }

                                HttpContext.Current.Response.Output.Write(sb.ToString());
                                HttpContext.Current.Response.Flush();
                                //HttpContext.Current.Response.End();
                                Response.SuppressContent = true;
                                HttpContext.Current.ApplicationInstance.CompleteRequest();

                            }
                            else if (ddlRptExport.SelectedItem.Text == "PDF")
                            {
                                Response.ContentType = "application/pdf";

                                response.AddHeader("Content-Disposition", "attachment;filename=\"" + ddlReportFilter.SelectedItem.Text + ".pdf" + "\"");

                                Response.Cache.SetCacheability(HttpCacheability.NoCache);

                                using (StringWriter sw = new StringWriter())
                                {
                                    using (HtmlTextWriter htw = new HtmlTextWriter(sw))
                                    {
                                        // instantiate a datagrid
                                        DataGrid dg = new DataGrid();
                                        dg.DataSource = DS.Tables[0];
                                        dg.DataBind();
                                        dg.RenderControl(htw);
                                        StringReader sr = new StringReader(sw.ToString());
                                        iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 5f, 5f, 5f, 5f);
                                        pdfDoc.SetPageSize(iTextSharp.text.PageSize.A4.Rotate());
                                        iTextSharp.text.html.simpleparser.HTMLWorker htmlparser = new iTextSharp.text.html.simpleparser.HTMLWorker(pdfDoc);
                                        iTextSharp.text.pdf.PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
                                        pdfDoc.Open();
                                        htmlparser.Parse(sr);
                                        pdfDoc.Close();
                                        response.Write(sw.ToString());
                                        //response.End();
                                        Response.Flush();
                                        // Response.End();  -- to avoid System.Threading.ThreadAbortException
                                        Response.SuppressContent = true;
                                        HttpContext.Current.ApplicationInstance.CompleteRequest();
                                    }
                                }

                            }
                            else if (ddlRptExport.SelectedItem.Text == "MSWORD")
                            {
                                Response.ContentType = "application/vnd.ms-word ";

                                response.AddHeader("Content-Disposition", "attachment;filename=\"" + ddlReportFilter.SelectedItem.Text + ".doc" + "\"");

                                Response.Cache.SetCacheability(HttpCacheability.NoCache);

                                using (StringWriter sw = new StringWriter())
                                {
                                    using (HtmlTextWriter htw = new HtmlTextWriter(sw))
                                    {
                                        // instantiate a datagrid
                                        DataGrid dg = new DataGrid();
                                        dg.DataSource = DS.Tables[0];
                                        dg.DataBind();
                                        dg.RenderControl(htw);
                                        response.Write(sw.ToString());
                                        //response.End();
                                        Response.Flush();
                                        // Response.End();  -- to avoid System.Threading.ThreadAbortException
                                        Response.SuppressContent = true;
                                        HttpContext.Current.ApplicationInstance.CompleteRequest();
                                    }
                                }
                            }
                        }
                    }

                    //return;

                    //response.Flush();
                    //response.Clear();
                }
            }
            catch (Exception ex)
            {
                objRpt.Write("Exception in Reports page on button Filter click event : " + ex.Message.ToString());
            }
            finally
            {
                //Response.End();
            }
        }

        public string GenerateApiReports()
        {
            //string apiUrl
            string responseFromServer = string.Empty;
            string responseBody = string.Empty;
            ReportProcess rptProcess = new ReportProcess();
            string apiUrlRequest = "http://localhost:49967/ReportFields.aspx/ReportListApi";
            try
            {

                WebRequest request = WebRequest.Create(apiUrlRequest);
                request.Method = "GET";
                request.ContentType = "application/json";

                using (WebResponse response = request.GetResponse())
                {

                    using (Stream dataStream = response.GetResponseStream())
                    {

                        StreamReader reader = new StreamReader(dataStream);
                        responseFromServer = reader.ReadToEnd();

                        rptProcess.TxtWrite(responseFromServer);
                        //Console.WriteLine(responseFromServer);
                    }
                }
                //HttpWebRequest request = (HttpWebRequest)WebRequest.Create(apiUrl);
                //request.Timeout = 20000;
                ////WebRequest request = WebRequest.Create(apiUrl);
                //request.Method = "GET";
                //request.ContentType = "application/json";

                //using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                //using (Stream responseStream = response.GetResponseStream())
                //using (StreamReader reader = new StreamReader(responseStream))
                //{

                //    responseBody = reader.ReadToEnd();
                //    //Console.WriteLine(responseBody);
                //}

                //using (WebResponse response = request.GetResponse())
                //{

                //    using (Stream dataStream = response.GetResponseStream())
                //    {

                //        StreamReader reader = new StreamReader(dataStream);
                //        responseFromServer = reader.ReadToEnd();


                //        Console.WriteLine(responseFromServer);
                //    }
                //}

            }
            catch (Exception ex)
            {
                rptProcess.TxtWrite(ex.ToString());
                rptProcess.TxtWrite(ex.StackTrace.ToString());
            }



            return responseFromServer;
        }




        [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
        public static string ReportListApi(List<ReportProcessList> reportList, string batchTime, string subjectBatch)
        {
            
            string s = "";
            string report = "";
            string FileTxnDate = string.Empty;
            string FileDateName = string.Empty;
            ReportProcess ApiObj = new ReportProcess();
            ApiObj.TxtWrite("REPORT PARAM" + reportList + "and" + batchTime);
            string responseFromServer = string.Empty;
            string filedatee = DateTime.Now.ToString("dd-MMM-yy");
            DateTime fileDateTime = DateTime.ParseExact(filedatee, "dd-MMM-yy", CultureInfo.InvariantCulture);
            DateTime previousDate = fileDateTime.AddDays(-1);
            string previousDateString = previousDate.ToString("dd-MMM-yy");
            string tempDate = "01-Mar-24";
            string RptPath = HttpContext.Current.Server.MapPath(@"Files\API_REPORT_FILES");
            string SrcPat = HttpContext.Current.Server.MapPath(@"Files\API_REPORT_FILES");
            string SharedPath = HttpContext.Current.Server.MapPath(@"Files\API_Shared_Folder_REPORTS");
            string AftersentMailPath = HttpContext.Current.Server.MapPath(@"Files\API_Sent_REPORTS");
            try
            {
                string DescPath = "";
                if (HttpContext.Current != null)
                {
                    DescPath = HttpContext.Current.Server.MapPath(@"Files\API_REPORT_FILES");

                }
                ApiObj.TxtWrite("Start");
                List<string> reports = new List<string>();
                List<Thread> threads = new List<Thread>();
                List<Task<string>> reportTasks = new List<Task<string>>();
                HttpResponse Response = HttpContext.Current.Response;
                string[] tasksArray = report.Split(',');
                foreach (var reportData in reportList)
                {
                    var ReconName = reportData.ReconName;
                    var CycleList = reportData.Cyclelist;
                    var FileDateList = reportData.FileName;
                    string formattedDate = "";
                    //
                    string FileNamedate = FileDateList.Substring(0, 8);
                    FileTxnDate = ApiObj.GetTxnFileDate(ReconName, FileNamedate);
                    FileDateName = FileTxnDate.Replace(@"\b", "");
                    Match match = Regex.Match(FileDateList, FileDateName);
                    if (match.Success)
                    {
                        string matchedValue = match.Value;
                        string extractedDate = string.Empty;
                        if (matchedValue.Contains(" "))
                        {
                            extractedDate = matchedValue.Split(' ')[0]; 
                        }
                        else
                        {
                            extractedDate = matchedValue.Split('_')[0]; 
                        }
                        string[] formats = 
                          { 
                                "ddMMyy",
                                "ddMMyyyy", 
                                "dd-MM-yyyy", 
                                "d-MMM-yyyy",
                                "yyyy-MM-dd",
                                "dd/MM/yyyy",
                                "MM/dd/yyyy"
                           };
                        DateTime dateTime;
                        bool isParsed = DateTime.TryParseExact(extractedDate, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime);
                        if (isParsed)
                        {
                            
                            formattedDate = dateTime.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
                        }

                        FileDateName = formattedDate;
                    }
                    reportTasks.Add(Task.Factory.StartNew(() =>
                    {
                        return ApiObj.ReportGenerationn(FileDateName, DescPath, ReconName, Response, RptPath, SrcPat, SharedPath, AftersentMailPath, CycleList, batchTime, subjectBatch);

                    }));
                    Thread.Sleep(2000);
                }                
                Task.WaitAll(reportTasks.ToArray());
                StringBuilder combinedMessage = new StringBuilder();
                foreach (var reportTask in reportTasks)
                {
                    combinedMessage.AppendLine(reportTask.Result);

                }
                responseFromServer = combinedMessage.ToString();
                ApiObj.TxtWrite("FINAL RESPONSE" + responseFromServer);
                ApiObj.TxtWrite("END");
            }
            catch (Exception ex)
            {

            }
            return responseFromServer;
        }


        protected void rblRptViewer_CheckedChanged(object sender, EventArgs e)
        {
            btnFilter.Text = "Filter";
            rblRptExport.Checked = false;
            rblRptViewer.Checked = true;
            btnFilter.Visible = true;
            btnExport.Visible = false;
        }
        protected void rblRptExport_CheckedChanged(object sender, EventArgs e)
        {

            btnFilter.Visible = false;
            btnExport.Visible = true;
            rblRptExport.Checked = true;
            rblRptViewer.Checked = false;
            ddlRptExport.Enabled = true;
            ddlRptExport.Items.Clear();
            ddlRptExport.Items.Add(new ListItem("--SELECT--", ""));
            ddlRptExport.Items.Add(new ListItem("PDF", "PDF"));
            ddlRptExport.Items.Add(new ListItem("EXCEL", "EXCEL"));
            //ddlRptExport.Items.Add(new ListItem("XLSX", "XLSX"));
            ddlRptExport.Items.Add(new ListItem("XLS", "XLS"));
            ddlRptExport.Items.Add(new ListItem("CSV", "CSV"));
            ddlRptExport.Items.Add(new ListItem("MSWORD", "MSWORD"));
            ddlRptExport.SelectedIndex = 0;
        }
        protected void chkBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string selected = "";
                int number = 0;
                string newList = "";
                selected = chkBranch.Items.Cast<ListItem>().Where(li => li.Selected).
                    Aggregate(selected, (current, item) => current + (item.Value + ','));
                selected = selected.TrimEnd(',');
                string list = selected.ToString();
                foreach (string item in list.Split(new char[] { ',' }))
                {
                    if (number > 0)
                    {
                        newList = newList + "," + "'" + item + "'";
                    }
                    else
                    {
                        newList = "'" + item + "'";
                    }
                    number++;
                }
                HttpContext.Current.Session["Checked_Branch"] = selected;
                DataTable Dt = new DataTable();
                if (chkBranch.SelectedIndex >= 0 && selected.ToString() != String.Empty)
                {
                    Dt.Rows.Clear();
                    Dt = objRpt.BindTerminal(chkTerminalId, newList.ToString(), Session["FinId"].ToString(), PageName);
                    Session["Terminal_Bind"] = Dt;
                    chkTerminalId.DataTextField = "TERMINAL_ID";
                    chkTerminalId.DataValueField = "TERMINAL_ID";
                    chkTerminalId.DataSource = Dt;
                    chkTerminalId.DataBind();
                }

                else
                {

                    //   Dt = objRpt.BindTerminal(chkTerminalId, Session["UnChecked_Branch"].ToString(), Session["FinId"].ToString(), PageName);
                    Dt = objRpt.BindTerminal(chkTerminalId, Session["Checked_Branch"].ToString(), Session["FinId"].ToString(), PageName);
                    Session["Terminal_UnBind"] = Dt;
                    if (Dt.Rows.Count > 0)
                    {
                        DataTable dtnew = new DataTable();
                        dtnew = (DataTable)Session["Terminal_Bind"];
                        foreach (DataRow drow in Dt.Rows)
                        {
                            foreach (DataRow dr in dtnew.Rows)
                            {
                                if (dr[0].ToString() == drow[0].ToString())
                                {
                                    String item = dr[0].ToString();
                                    chkTerminalId.Items.Remove(item);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                objRpt.Write("Exception in Reports page on chkBranch_SelectedIndexChanged event : " + ex.Message.ToString());

            }
        }
        //protected void chkBranch_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        string selected = "";
        //        selected = chkBranch.Items.Cast<ListItem>().Where(li => li.Selected).
        //            Aggregate(selected, (current, item) => current + (item.Value + ','));
        //        selected = selected.TrimEnd(',');
        //        HttpContext.Current.Session["Checked_Branch"] = selected;
        //        DataTable Dt = new DataTable();
        //        if (chkBranch.SelectedIndex >= 0 && selected.ToString() != String.Empty)
        //        {
        //            Dt.Rows.Clear();
        //            Dt = objRpt.BindTerminal(chkTerminalId, selected.ToString(), Session["FinId"].ToString(), PageName);
        //            Session["Terminal_Bind"] = Dt;
        //            chkTerminalId.DataTextField = "TERMINAL_NAME";
        //            chkTerminalId.DataValueField = "TERMINAL_ID";
        //            chkTerminalId.DataSource = Dt;
        //            chkTerminalId.DataBind();
        //        }

        //        else
        //        {

        //            //   Dt = objRpt.BindTerminal(chkTerminalId, Session["UnChecked_Branch"].ToString(), Session["FinId"].ToString(), PageName);
        //            Dt = objRpt.BindTerminal(chkTerminalId, Session["Checked_Branch"].ToString(), Session["FinId"].ToString(), PageName);
        //            Session["Terminal_UnBind"] = Dt;
        //            if (Dt.Rows.Count > 0)
        //            {
        //                DataTable dtnew = new DataTable();
        //                dtnew = (DataTable)Session["Terminal_Bind"];
        //                foreach (DataRow drow in Dt.Rows)
        //                {
        //                    foreach (DataRow dr in dtnew.Rows)
        //                    {
        //                        if (dr[0].ToString() == drow[0].ToString())
        //                        {
        //                            String item = dr[0].ToString();
        //                            chkTerminalId.Items.Remove(item);
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        objRpt.Write("Exception in Reports page on chkBranch_SelectedIndexChanged event : " + ex.Message.ToString());

        //    }
        //}
        protected void chkMerchantId_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string selected = "";
                selected = chkMerchantId.Items.Cast<ListItem>().Where(li => li.Selected).
                    //Aggregate(selected, (current, item) => current + (item.Value + ','));
                    Aggregate(selected, (current, item) => current + ("\'" + item.Value + "\'" + ','));
                selected = selected.TrimEnd(',');
                HttpContext.Current.Session["Checked_Merchant"] = selected;
                DataTable Dt = new DataTable();
                if (chkMerchantId.SelectedIndex >= 0 && selected.ToString() != String.Empty)
                {
                    Dt.Rows.Clear();
                    Dt = objRpt.BindPOS(chkPosId, selected.ToString(), Session["FinId"].ToString(), PageName);
                    Session["POS_Bind"] = Dt;
                    chkPosId.DataTextField = "POS_MACHINE_ID";
                    chkPosId.DataValueField = "POS_MACHINE_ID";
                    chkPosId.DataSource = Dt;
                    chkPosId.DataBind();
                }

                else
                {

                    //Dt = objRpt.BindMerchant(chkMerchantId, Session["UnChecked_Merchant"].ToString(), Session["FinId"].ToString(), PageName);
                    Dt = objRpt.BindPOS(chkPosId, Session["Checked_Merchant"].ToString(), Session["FinId"].ToString(), PageName);
                    Session["POS_UnBind"] = Dt;
                    if (Dt.Rows.Count > 0)
                    {
                        DataTable dtnew = new DataTable();
                        dtnew = (DataTable)Session["POS_Bind"];
                        foreach (DataRow drow in Dt.Rows)
                        {
                            foreach (DataRow dr in dtnew.Rows)
                            {
                                if (dr[0].ToString() == drow[0].ToString())
                                {
                                    String item = dr[0].ToString();
                                    chkPosId.Items.Remove(item);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                objRpt.Write("Exception in Reports page on chkMerchantId_SelectedIndexChanged event : " + ex.Message.ToString());
            }
        }
        protected void chkBranch_DataBound(object sender, EventArgs e)
        {
            try
            {
                List<ListItem> selected = chkBranch.Items.Cast<ListItem>()
                    .Where(li => li.Selected)
                    .ToList();
                HttpContext.Current.Session["Checked_Branch"] = selected;

                foreach (ListItem Item in chkBranch.Items)
                {
                    if (Item.Selected == false)
                    {
                        HttpContext.Current.Session["UnChecked_Branch"] = Item;
                    }
                }
            }
            catch (Exception ex)
            {

                objRpt.Write("Exception in Reports page on chkBranch_DataBound event : " + ex.Message.ToString());
            }
        }
        protected void chkMerchantId_DataBound(object sender, EventArgs e)
        {
            try
            {
                List<ListItem> selected = chkMerchantId.Items.Cast<ListItem>()
                    .Where(li => li.Selected)
                    .ToList();
                HttpContext.Current.Session["Checked_Merchant"] = selected;

                foreach (ListItem Item in chkMerchantId.Items)
                {
                    if (Item.Selected == false)
                    {
                        HttpContext.Current.Session["UnChecked_Merchant"] = Item;
                    }
                }
            }
            catch (Exception ex)
            {

                objRpt.Write("Exception in Reports page on chkMerchantId_DataBound event : " + ex.Message.ToString());
            }
        }

        private void ExporttoExcel(DataTable table)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearContent();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.Buffer = true;
            HttpContext.Current.Response.ContentType = "application/ms-excel";
            //HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
            HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment;filename=Reports.xls");

            HttpContext.Current.Response.Charset = "utf-8";
            HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");
            //sets font
            HttpContext.Current.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            HttpContext.Current.Response.Write("<BR><BR><BR>");
            //sets the table border, cell spacing, border color, font of the text, background, foreground, font height
            HttpContext.Current.Response.Write("<Table border='1' bgColor='#ffffff' " +
              "borderColor='#000000' cellSpacing='0' cellPadding='0' " +
              "style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
            //am getting my grid's column headers
            int columnscount = table.Columns.Count;

            for (int j = 0; j < columnscount; j++)
            {      //write in new column
                HttpContext.Current.Response.Write("<Td>");
                //Get column headers  and make it as bold in excel columns
                HttpContext.Current.Response.Write("<B>");
                //HttpContext.Current.Response.Write(GridView_Result.Columns[j].HeaderText.ToString());
                HttpContext.Current.Response.Write(table.Columns[j].ColumnName.ToString());
                HttpContext.Current.Response.Write("</B>");
                HttpContext.Current.Response.Write("</Td>");
            }
            HttpContext.Current.Response.Write("</TR>");
            foreach (DataRow row in table.Rows)
            {//write in new row
                HttpContext.Current.Response.Write("<TR>");
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    HttpContext.Current.Response.Write("<Td>");
                    HttpContext.Current.Response.Write(row[i].ToString());
                    HttpContext.Current.Response.Write("</Td>");
                }

                HttpContext.Current.Response.Write("</TR>");
            }
            HttpContext.Current.Response.Write("</Table>");
            HttpContext.Current.Response.Write("</font>");
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();
        }

        //protected void ExportExcel(DataTable dt)
        //{


        //    if (dt == null || dt.Rows.Count == 0) return;

        //    var xlApp = new Excel.Application();
        //    //Is this used?
        //    CultureInfo CurrentCI = Thread.CurrentThread.CurrentCulture;

        //    Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");

        //    Excel.Workbooks workbooks = xlApp.Workbooks;

        //    Excel.Range range;

        //    Excel.Workbook workbook = workbooks.Add();
        //    Excel.Worksheet worksheet = workbook.Worksheets[1];

        //    long totalCount = dt.Rows.Count;
        //    long rowRead = 0;
        //    float percent = 0;

        //    for (var i = 0; i < dt.Columns.Count; i++)
        //    {
        //        worksheet.Cells[1, i + 1] = dt.Columns[i].ColumnName;

        //        range = worksheet.Cells[1, i + 1];
        //        range.Interior.ColorIndex = 15;
        //        range.Font.Bold = true;
        //    }

        //    for (var r = 0; r < dt.Rows.Count; r++)
        //    {
        //        for (var i = 0; i < dt.Columns.Count; i++)
        //        {
        //            worksheet.Cells[r + 2, i + 1] = dt.Rows[r][i].ToString();
        //        }

        //        rowRead++;

        //        //is this used?
        //        percent = ((float)(100 * rowRead)) / totalCount;
        //    }

        //    Microsoft.Office.Interop.Excel.Range columns = worksheet.UsedRange.Columns;
        //    columns.AutoFit();

        //    worksheet.Rows[1].Insert();
        //    Excel.Range newRow = worksheet.Rows[1];
        //    Excel.Range newCell = newRow.Cells[1];
        //    newCell.Value = DateTime.Now.ToString("yyyy-MM-dd");

        //    xlApp.Visible = true;
        //}

        private void ExportExcelnew(DataTable dt)
        {
            string data = null;
            int i = 0;
            int j = 0;

            Excell.Application xlApp;
            Excell.Workbook xlWorkBook;
            Excell.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;

            xlApp = new Excell.Application();
            xlWorkBook = xlApp.Workbooks.Add(misValue);
            xlWorkSheet = (Excell.Worksheet)xlWorkBook.Worksheets.get_Item(1);


            for (i = 0; i <= dt.Rows.Count - 1; i++)
            {
                for (j = 0; j <= dt.Columns.Count - 1; j++)
                {
                    data = dt.Rows[i].ItemArray[j].ToString();
                    xlWorkSheet.Cells[i + 1, j + 1] = data;
                }
            }

            xlWorkBook.SaveAs("csharp.net-informations.xls", Excell.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excell.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
            xlWorkBook.Close(true, misValue, misValue);
            xlApp.Quit();

            releaseObject(xlWorkSheet);
            releaseObject(xlWorkBook);
            releaseObject(xlApp);


        }

        private void releaseObject(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception ex)
            {
                obj = null;
                //MessageBox.Show("Exception Occured while releasing object " + ex.ToString());
            }
            finally
            {
                GC.Collect();
            }
        }
        public void clear()
        {
            txtStartSettlementDate.Enabled = false;
            txtEndSettlementDate.Enabled = false;
            txtStartTransactionDate.Enabled = false;
            txtEndTransactionDate.Enabled = false;
            txtTxnStartTime.Enabled = false;
            txtTxnEndTime.Enabled = false;
            ddlNetworkName.Enabled = false;
            ddlcardtype.Enabled = false;
            ddlTxnType.Enabled = false;
            ddlreportgroup.Enabled = false;
            ddlTxnNature.Enabled = false;
            ddlDomInt.Enabled = false;
            ddlReasonType.Enabled = false;
            ddlCycle.Enabled = false;
            ddlBin.Enabled = false;
            ddlReconType.Enabled = false;
            ddlAgent.Enabled = false;
            ddlDeviceType.Enabled = false;
            ddlFileType.Enabled = false;
            DdlAtmtype.Enabled = false;
            ddlDisputeStatus.Enabled = false;
            ddlCurrencyCode.Enabled = false;
            ddlBaseentity.Enabled = false;
            //chkAllBranch.Enabled = false;
            //chkAllchkPosId.Enabled = false;
            //chkAllMerchantId.Enabled = false;
            //chkAllTerminal.Enabled = false;
            chkBranch.Enabled = false;
            chkMerchantId.Enabled = false;
            chkPosId.Enabled = false;
            chkTerminalId.Enabled = false;
        }
        protected void Btnterminaldet_Click(object sender, EventArgs e)
        {
            objRpt.BindBranch(chkBranch, Session["FinId"].ToString(), Session["UserName"].ToString(), PageName);
            objRpt.BindTerminalId(chkTerminalId, Session["FinId"].ToString(), Session["UserName"].ToString(), PageName);
            objRpt.BindMerchantNameReport(chkMerchantId, Session["FinId"].ToString(), PageName);
            objRpt.BindPosId(chkPosId, Session["FinId"].ToString(), PageName);
        }


        private bool TryParseBatchTime(string batchTimeStr, out TimeSpan batchTime)
        {
            batchTime = TimeSpan.Zero;
            string[] parts = batchTimeStr.Split(':');

            if (parts.Length == 3)
            {
                int hours, minutes, seconds;
                if (int.TryParse(parts[0], out hours) &&
                    int.TryParse(parts[1], out minutes) &&
                    int.TryParse(parts[2], out seconds))
                {
                    batchTime = new TimeSpan(hours, minutes, seconds);
                    return true;
                }
            }

            return false;
        }
        private TimeSpan RoundToNearestFiveMinutes(TimeSpan time)
        {
            int totalMinutes = (int)time.TotalMinutes;
            int roundedMinutes = (totalMinutes + 2) / 5 * 5;
            return new TimeSpan(time.Hours, roundedMinutes % 60, 0);
        }



    }
}