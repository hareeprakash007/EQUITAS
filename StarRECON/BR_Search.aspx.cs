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
using Recon_Configuration;
namespace StarRECON
{
    public partial class BR_Search : System.Web.UI.Page
    {
        private string ScreenName = "BR Search";
        BL_BR_Search objSearch = new BL_BR_Search();

        string Msg = string.Empty;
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
                    if (Session["Mode"].ToString() == "M")
                    {
                        objSearch.BindFinancial(ddlFinName, "BR_Search.aspx", false);
                        visibleFn();

                    }
                    if (Session["Mode"].ToString() == "C")
                    {
                        objSearch.BindFinancial(ddlFinName, "BR_Search.aspx", false);
                        visibleFn();

                    }
                    if (Session["Mode"].ToString() == "D")
                    {
                        objSearch.BindFinancial(ddlFinName, "BR_Search.aspx", false);
                        visibleFn();

                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objSearch.Write("BRSEARCH:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }

        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            try
            {
                objSearch.Write("btnExport_Click event is clicked");

                if (Session["Mode"].ToString() == "C")
                {
                    if (ddlDownloadRpt.SelectedIndex == 0)
                    { }
                    else
                    {
                        objSearch.gridPopulate(GridBRSearch, Session["FinId"].ToString(), Session["ddlFinName"].ToString(), Session["txtReceiptNo"].ToString(), Session["txtTxnSequenceNo"].ToString(), Session["txtLoanAccountNo"].ToString(), Session["txtPayInSlipNo"].ToString(), Session["txtChequeNo"].ToString(), Session["txtLoanNo"].ToString());
                        ExportExcel();
                    }
                }

                if (Session["Mode"].ToString() == "M")
                {
                    if (ddlDownloadRpt.SelectedIndex == 0)
                    { }
                    else
                    {
                        objSearch.gridPopulate(GridBRSearch, Session["FinId"].ToString(), Session["ddlFinName"].ToString(), Session["txtReceiptNo"].ToString(), Session["txtTxnSequenceNo"].ToString(), Session["txtLoanAccountNo"].ToString(), Session["txtPayInSlipNo"].ToString(), Session["txtChequeNo"].ToString(), Session["txtLoanNo"].ToString());
                        ExportExcel();
                    }
                }

                if (Session["Mode"].ToString() == "D")
                {
                    if (ddlDownloadRpt.SelectedIndex == 0)
                    { }
                    else
                    {
                        objSearch.gridPopulate(GridBRSearch, Session["FinId"].ToString(), Session["ddlFinName"].ToString(), Session["txtReceiptNo"].ToString(), Session["txtTxnSequenceNo"].ToString(), Session["txtLoanAccountNo"].ToString(), Session["txtPayInSlipNo"].ToString(), Session["txtChequeNo"].ToString(), Session["txtLoanNo"].ToString());
                        ExportExcel();
                    }

                }
            }
            catch (Exception ex)
            {
                objSearch.Write("Exception in Br Search Page event : " + ex.Message.ToString());
            }
            finally
            {
                Response.End();
            }
        }



        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (ddlFinName.SelectedValue != "0")
            {
                ddlFinName.SelectedItem.Text = ddlFinName.SelectedItem.Text;
            }
            else
            {

                ddlFinName.SelectedItem.Text = "";
            }

            if (Session["Mode"].ToString() == "C")
            {
                objSearch.gridPopulate(GridBRSearch, Session["FinId"].ToString(), ddlFinName.SelectedItem.Text, txtReceiptNo.Text, txtTxnSequenceNo.Text, txtLoanAccountNo.Text, txtPayInSlipNo.Text, txtChequeNo.Text, txtLoanNo.Text);
                ddlEnable();
                objSearch.BindFinancial(ddlFinName, "BR_Search.aspx", false);
                clearAll();
            }
            if (Session["Mode"].ToString() == "M")
            {
                objSearch.gridPopulate(GridBRSearch, Session["FinId"].ToString(), ddlFinName.SelectedItem.Text, txtReceiptNo.Text, txtTxnSequenceNo.Text, txtLoanAccountNo.Text, txtPayInSlipNo.Text, txtChequeNo.Text, txtLoanNo.Text);
                ddlEnable();
                objSearch.BindFinancial(ddlFinName, "BR_Search.aspx", false);
                clearAll();
            }
            if (Session["Mode"].ToString() == "D")
            {
                objSearch.gridPopulate(GridBRSearch, Session["FinId"].ToString(), ddlFinName.SelectedItem.Text, txtReceiptNo.Text, txtTxnSequenceNo.Text, txtLoanAccountNo.Text, txtPayInSlipNo.Text, txtChequeNo.Text, txtLoanNo.Text);
                ddlEnable();
                objSearch.BindFinancial(ddlFinName, "BR_Search.aspx", false);
                clearAll();
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Recon.aspx", false);
        }
        private void clearAll()
        {

            ddlFinName.SelectedValue = "0";
            txtReceiptNo.Text = "";
            txtTxnSequenceNo.Text = "";
            txtLoanAccountNo.Text = "";
            txtPayInSlipNo.Text = "";
            txtChequeNo.Text = "";
            txtLoanNo.Text = "";
        }

        private void ddlEnable()
        {
            ddlDownloadRpt.Visible = true;
            btnDownload.Visible = true;
            ddlDownloadRpt.Items.Clear();
            ddlDownloadRpt.Items.Add(new ListItem("Download As", ""));
            ddlDownloadRpt.Items.Add(new ListItem("EXCEL", "EXCEL"));
            ddlDownloadRpt.Items.Add(new ListItem("CSV", "CSV"));
            ddlDownloadRpt.Items.Add(new ListItem("XLS", "XLS"));
            ddlDownloadRpt.SelectedIndex = 0;
        }

        private void visibleFn()
        {
            btnSearch.Visible = true;
            btnCancel.Visible = true;
            ddlDownloadRpt.Visible = false;
            btnDownload.Visible = false;

        }

        private void ExportExcel()
        {

            DataSet DS = objSearch.fillDs();

            HttpResponse response = HttpContext.Current.Response;

            if (ddlDownloadRpt.SelectedItem.Text == "EXCEL")
            {

                char quates = '\'';
                Response.ClearContent();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "SearchReport" + ".xls" + "\""));
                Response.ContentType = "application/ms-excel";
                DataTable dt = DS.Tables[0];
                string str = string.Empty;
                dt.Columns.Remove("FIN_ID");
                dt.Columns[0].ColumnName = "TRANSACTION DATE";
                dt.Columns[1].ColumnName = "AMOUNT";
                dt.Columns[2].ColumnName = "TRANSACTION SEQUENCE NUMBER";
                dt.Columns[3].ColumnName = "LOAN ACCOUNT NUMBER";
                dt.Columns[4].ColumnName = "PAYIN SLIP NUMBER";
                dt.Columns[5].ColumnName = "UTR/CHEQUE NUMBER";
                dt.Columns[6].ColumnName = "RECEIPT NUMBER";
                dt.Columns[8].ColumnName = "TRANSACTION STATUS";
                dt.Columns[9].ColumnName = "LOAN NUMBER";
                dt.Columns[10].ColumnName = " FINANCIAL NAME";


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



            }
            else if (ddlDownloadRpt.SelectedItem.Text == "XLS")
            {

                char quates = '\'';
                Response.ClearContent();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "SearchReport" + ".xls" + "\""));
                Response.ContentType = "application/ms-excel";
                DataTable dt = DS.Tables[0];
                string str = string.Empty;
                dt.Columns.Remove("FIN_ID");
                dt.Columns[0].ColumnName = "TRANSACTION DATE";
                dt.Columns[1].ColumnName = "AMOUNT";
                dt.Columns[2].ColumnName = "TRANSACTION SEQUENCE NUMBER";
                dt.Columns[3].ColumnName = "LOAN ACCOUNT NUMBER";
                dt.Columns[4].ColumnName = "PAYIN SLIP NUMBER";
                dt.Columns[5].ColumnName = "UTR/CHEQUE NUMBER";
                dt.Columns[6].ColumnName = "RECEIPT NUMBER";
                dt.Columns[8].ColumnName = "TRANSACTION STATUS";
                dt.Columns[9].ColumnName = "LOAN NUMBER";
                dt.Columns[10].ColumnName = " FINANCIAL NAME";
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

            }
            else if (ddlDownloadRpt.SelectedItem.Text == "CSV")
            {
                HttpContext.Current.Response.Clear();

                HttpContext.Current.Response.Buffer = true;
                HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=\"" + "SearchReport" + ".csv" + "\"");
                HttpContext.Current.Response.Charset = string.Empty;
                HttpContext.Current.Response.ContentType = "application/text";

                StringBuilder sb = new StringBuilder();

                DataTable dt = DS.Tables[0];
                dt.Columns.Remove("FIN_ID");
                dt.Columns[0].ColumnName = "TRANSACTION DATE";
                dt.Columns[1].ColumnName = "AMOUNT";
                dt.Columns[2].ColumnName = "TRANSACTION SEQUENCE NUMBER";
                dt.Columns[3].ColumnName = "LOAN ACCOUNT NUMBER";
                dt.Columns[4].ColumnName = "PAYIN SLIP NUMBER";
                dt.Columns[5].ColumnName = "UTR/CHEQUE NUMBER";
                dt.Columns[6].ColumnName = "RECEIPT NUMBER";
                dt.Columns[8].ColumnName = "TRANSACTION STATUS";
                dt.Columns[9].ColumnName = "LOAN NUMBER";
                dt.Columns[10].ColumnName = " FINANCIAL NAME";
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
                HttpContext.Current.Response.End();
            }
            response.Flush();
            response.Clear();
        }
    }
}

